using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Linkup.infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PostUpdated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "comment_count",
                table: "posts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "like_count",
                table: "posts",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "comment_count",
                table: "posts");

            migrationBuilder.DropColumn(
                name: "like_count",
                table: "posts");
        }
    }
}
