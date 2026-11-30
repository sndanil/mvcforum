using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MvcForum.Core.Data.EfMigrations
{
    /// <inheritdoc />
    public partial class PostAlwaysExpanded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AlwaysExpanded",
                table: "Post",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AlwaysExpanded",
                table: "Post");
        }
    }
}
