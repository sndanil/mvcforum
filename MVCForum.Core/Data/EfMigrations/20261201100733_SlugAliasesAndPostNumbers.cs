using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MvcForum.Core.Data.EfMigrations
{
    /// <inheritdoc />
    public partial class SlugAliasesAndPostNumbers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "Post_Number_seq");

            migrationBuilder.AddColumn<long>(
                name: "Number",
                table: "Post",
                type: "bigint",
                nullable: true);

            // существующие сообщения нумеруем по дате создания
            migrationBuilder.Sql(
                "update \"Post\" p set \"Number\" = s.n from (select \"Id\", row_number() over (order by \"DateCreated\", \"Id\") as n from \"Post\") s where s.\"Id\" = p.\"Id\";");

            migrationBuilder.AlterColumn<long>(
                name: "Number",
                table: "Post",
                type: "bigint",
                nullable: false,
                defaultValueSql: "nextval('\"Post_Number_seq\"')",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.Sql("select setval('\"Post_Number_seq\"', coalesce((select max(\"Number\") from \"Post\"), 1));");

            migrationBuilder.CreateTable(
                name: "TopicSlugAlias",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Slug = table.Column<string>(type: "citext", nullable: true),
                    Topic_Id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TopicSlugAlias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TopicSlugAlias_Topic_Topic_Id",
                        column: x => x.Topic_Id,
                        principalTable: "Topic",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Post_Number",
                table: "Post",
                column: "Number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TopicSlugAlias_Slug",
                table: "TopicSlugAlias",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TopicSlugAlias_Topic_Id",
                table: "TopicSlugAlias",
                column: "Topic_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TopicSlugAlias");

            migrationBuilder.DropIndex(
                name: "IX_Post_Number",
                table: "Post");

            migrationBuilder.DropColumn(
                name: "Number",
                table: "Post");

            migrationBuilder.DropSequence(
                name: "Post_Number_seq");
        }
    }
}
