using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MvcForum.Core.Data.EfMigrations
{
    /// <inheritdoc />
    public partial class PostHighlight : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Highlight",
                table: "Post",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Highlight",
                table: "Post");
        }
    }
}
