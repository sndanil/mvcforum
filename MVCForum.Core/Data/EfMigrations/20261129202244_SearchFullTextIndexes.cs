using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MvcForum.Core.Data.EfMigrations
{
    /// <summary>
    /// GIN-индексы для полнотекстового поиска с русской морфологией.
    /// </summary>
    public partial class SearchFullTextIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "CREATE INDEX IF NOT EXISTS ix_post_fts ON \"Post\" USING gin (to_tsvector('russian', (\"PostContent\")::text));");
            migrationBuilder.Sql(
                "CREATE INDEX IF NOT EXISTS ix_topic_fts ON \"Topic\" USING gin (to_tsvector('russian', (\"Name\")::text));");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP INDEX IF EXISTS ix_post_fts;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS ix_topic_fts;");
        }
    }
}
