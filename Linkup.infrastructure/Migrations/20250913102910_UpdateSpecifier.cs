using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Linkup.infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSpecifier : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_posts_users_UserId1",
                table: "posts");

            migrationBuilder.DropIndex(
                name: "IX_posts_UserId1",
                table: "posts");

            migrationBuilder.DropColumn(
                name: "UserId1",
                table: "posts");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "UserId1",
                table: "posts",
                type: "char(36)",
                nullable: true,
                collation: "ascii_general_ci");

            migrationBuilder.CreateIndex(
                name: "IX_posts_UserId1",
                table: "posts",
                column: "UserId1");

            migrationBuilder.AddForeignKey(
                name: "FK_posts_users_UserId1",
                table: "posts",
                column: "UserId1",
                principalTable: "users",
                principalColumn: "id");
        }
    }
}
