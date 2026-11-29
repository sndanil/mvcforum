using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MvcForum.Core.Data.EfMigrations
{
    /// <summary>
    /// Индексы для поиска по подстроке. Поиск использует lower(поле) LIKE '%слово%':
    /// citext сравнивает регистронезависимо, но планировщик PostgreSQL такой индекс
    /// не берёт, поэтому индексируется именно lower(...).
    /// </summary>
    public partial class SearchTrigramIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS pg_trgm;");
            migrationBuilder.Sql(
                "CREATE INDEX IF NOT EXISTS ix_post_content_trgm ON \"Post\" USING gin ((lower((\"PostContent\")::text)) gin_trgm_ops);");
            migrationBuilder.Sql(
                "CREATE INDEX IF NOT EXISTS ix_topic_name_trgm ON \"Topic\" USING gin ((lower((\"Name\")::text)) gin_trgm_ops);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP INDEX IF EXISTS ix_post_content_trgm;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS ix_topic_name_trgm;");
        }
    }
}