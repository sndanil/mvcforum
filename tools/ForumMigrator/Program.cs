// Перенос данных MVCForum: MSSQL -> PostgreSQL.
//
// Схема в PostgreSQL создаётся самим приложением (EF Core migrations), поэтому
// утилита только заливает строки. Таблицы, колонки и типы совпадают 1:1,
// ключи — GUID, identity-колонок нет.
//
// Запуск:
//   ForumMigrator "<mssql-cs>" "<pg-cs>" [--verify-only]
//
// Требования: роль PG должна быть superuser на время загрузки (для
// session_replication_role = replica), после — вернуть обычные права.

using Microsoft.Data.SqlClient;
using Npgsql;
using NpgsqlTypes;

if (args.Length < 2)
{
    Console.WriteLine("usage: ForumMigrator <mssql-cs> <pg-cs> [--verify-only]");
    return 1;
}

var mssqlCs = args[0];
var pgCs = args[1];
var verifyOnly = args.Contains("--verify-only", StringComparer.OrdinalIgnoreCase);

var skipTables = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
{
    "__EFMigrationsHistory"
};

await using var pg = new NpgsqlConnection(pgCs);
await pg.OpenAsync();

var tables = await LoadTablesAsync(pg);
Console.WriteLine($"таблиц для переноса: {tables.Count}");

if (!verifyOnly)
{
    await TruncateAsync(pg, tables);

    await using (var cmd = new NpgsqlCommand("set session_replication_role = replica", pg))
        await cmd.ExecuteNonQueryAsync();

    var totalRows = 0;
    foreach (var table in tables)
    {
        var rows = await CopyTableAsync(mssqlCs, pg, table);
        totalRows += rows;
        Console.WriteLine($"  {table.Name,-28} {rows,7} строк");
    }

    await using (var cmd = new NpgsqlCommand("set session_replication_role = default", pg))
        await cmd.ExecuteNonQueryAsync();

    Console.WriteLine($"всего перенесено строк: {totalRows}");
}

Console.WriteLine();
Console.WriteLine("=== сверка количества строк ===");
var bad = 0;
foreach (var table in tables)
{
    var ms = await CountMySqlAsync(mssqlCs, table.Name);
    var pgs = await CountPgAsync(pg, table.Name);
    var ok = ms == pgs;
    if (!ok) bad++;
    Console.WriteLine($"  {table.Name,-28} mssql={ms,7} pg={pgs,7} {(ok ? "ok" : "РАСХОЖДЕНИЕ")}");
}

Console.WriteLine(bad == 0 ? "\nвсе таблицы совпали" : $"\nрасхождений: {bad}");
return bad == 0 ? 0 : 2;

// ---------------------------------------------------------------- helpers

static async Task<List<TableInfo>> LoadTablesAsync(NpgsqlConnection pg)
{
    var tables = new List<TableInfo>();

    await using (var cmd = new NpgsqlCommand(
        "select table_name from information_schema.tables where table_schema = 'public' and table_type = 'BASE TABLE' order by table_name", pg))
    await using (var reader = await cmd.ExecuteReaderAsync())
    {
        while (await reader.ReadAsync())
            tables.Add(new TableInfo { Name = reader.GetString(0) });
    }

    foreach (var table in tables)
    {
        await using var cmd = new NpgsqlCommand(
            "select column_name, data_type, udt_name from information_schema.columns where table_schema = 'public' and table_name = @t order by ordinal_position", pg);
        cmd.Parameters.AddWithValue("t", table.Name);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            table.Columns.Add(new ColumnInfo
            {
                Name = reader.GetString(0),
                DataType = reader.GetString(1),
                UdtName = reader.GetString(2)
            });
        }
    }

    return tables.Where(t => !t.Name.StartsWith("__", StringComparison.Ordinal)).ToList();
}

static async Task TruncateAsync(NpgsqlConnection pg, List<TableInfo> tables)
{
    var list = string.Join(", ", tables.Select(t => Quote(t.Name)));
    await using var cmd = new NpgsqlCommand($"truncate table {list} cascade", pg);
    await cmd.ExecuteNonQueryAsync();
    Console.WriteLine("таблицы очищены");
}

static async Task<int> CopyTableAsync(string mssqlCs, NpgsqlConnection pg, TableInfo table)
{
    var columns = table.Columns.Select(c => c.Name).ToList();
    var msColumns = string.Join(", ", columns.Select(c => "[" + c + "]"));
    var pgColumns = string.Join(", ", columns.Select(Quote));
    var paramNames = columns.Select((_, i) => "@p" + i).ToList();
    var insertSql = $"insert into {Quote(table.Name)} ({pgColumns}) values ({string.Join(", ", paramNames)})";

    await using var ms = new SqlConnection(mssqlCs);
    await ms.OpenAsync();

    await using var select = new SqlCommand($"select {msColumns} from [{table.Name}]", ms);
    await using var reader = await select.ExecuteReaderAsync();

    await using var insert = new NpgsqlCommand(insertSql, pg);
    for (var i = 0; i < columns.Count; i++)
    {
        var column = table.Columns[i];
        insert.Parameters.Add(new NpgsqlParameter(paramNames[i], MapDbType(column))
        {
            Value = DBNull.Value
        });
    }

    insert.Prepare();

    var count = 0;
    while (await reader.ReadAsync())
    {
        for (var i = 0; i < columns.Count; i++)
        {
            var value = reader.GetValue(i);
            if (value is DBNull)
            {
                insert.Parameters[i].Value = DBNull.Value;
                continue;
            }

            insert.Parameters[i].Value = Normalize(value, table.Columns[i]);
        }

        await insert.ExecuteNonQueryAsync();
        count++;
    }

    return count;
}

static object Normalize(object value, ColumnInfo column)
{
    return column.DataType switch
    {
        "uuid" => value is Guid g ? g : Guid.Parse(value.ToString()!),
        "boolean" => value is bool b ? b : Convert.ToBoolean(value),
        "integer" => Convert.ToInt32(value),
        "bigint" => Convert.ToInt64(value),
        "timestamp without time zone" => value is DateTime dt
            ? DateTime.SpecifyKind(dt, DateTimeKind.Unspecified)
            : (object)value,
        "numeric" => Convert.ToDecimal(value),
        "double precision" => Convert.ToDouble(value),
        "real" => Convert.ToSingle(value),
        _ => value is string s ? s : value.ToString()
    };
}

static NpgsqlDbType MapDbType(ColumnInfo column)
{
    if (column.UdtName == "citext") return NpgsqlDbType.Unknown;

    return column.DataType switch
    {
        "uuid" => NpgsqlDbType.Uuid,
        "boolean" => NpgsqlDbType.Boolean,
        "integer" => NpgsqlDbType.Integer,
        "bigint" => NpgsqlDbType.Bigint,
        "timestamp without time zone" => NpgsqlDbType.Timestamp,
        "numeric" => NpgsqlDbType.Numeric,
        "double precision" => NpgsqlDbType.Double,
        "real" => NpgsqlDbType.Real,
        "character varying" => NpgsqlDbType.Varchar,
        _ => NpgsqlDbType.Text
    };
}

static string Quote(string identifier) => "\"" + identifier.Replace("\"", "\"\"") + "\"";

static async Task<int> CountMySqlAsync(string cs, string table)
{
    await using var conn = new SqlConnection(cs);
    await conn.OpenAsync();
    await using var cmd = new SqlCommand($"select count(*) from [{table}]", conn);
    return Convert.ToInt32(await cmd.ExecuteScalarAsync());
}

static async Task<int> CountPgAsync(NpgsqlConnection pg, string table)
{
    await using var cmd = new NpgsqlCommand($"select count(*) from {Quote(table)}", pg);
    return Convert.ToInt32(await cmd.ExecuteScalarAsync());
}

internal sealed class TableInfo
{
    public string Name { get; set; } = "";
    public List<ColumnInfo> Columns { get; } = new();
}

internal sealed class ColumnInfo
{
    public string Name { get; set; } = "";
    public string DataType { get; set; } = "";
    public string UdtName { get; set; } = "";
}
