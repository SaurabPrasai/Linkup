using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Linkup.infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class COUNTREMOVED : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_likes_posts_PostId",
                table: "likes");

            migrationBuilder.DropForeignKey(
                name: "FK_likes_users_UserId",
                table: "likes");

            migrationBuilder.DropColumn(
                name: "count",
                table: "likes");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "likes",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "PostId",
                table: "likes",
                newName: "post_id");

            migrationBuilder.RenameIndex(
                name: "IX_likes_UserId",
                table: "likes",
                newName: "IX_likes_user_id");

            migrationBuilder.RenameIndex(
                name: "IX_likes_PostId",
                table: "likes",
                newName: "IX_likes_post_id");

            migrationBuilder.AddForeignKey(
                name: "FK_likes_posts_post_id",
                table: "likes",
                column: "post_id",
                principalTable: "posts",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_likes_users_user_id",
                table: "likes",
                column: "user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_likes_posts_post_id",
                table: "likes");

            migrationBuilder.DropForeignKey(
                name: "FK_likes_users_user_id",
                table: "likes");

            migrationBuilder.RenameColumn(
                name: "user_id",
                table: "likes",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "post_id",
                table: "likes",
                newName: "PostId");

            migrationBuilder.RenameIndex(
                name: "IX_likes_user_id",
                table: "likes",
                newName: "IX_likes_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_likes_post_id",
                table: "likes",
                newName: "IX_likes_PostId");

            migrationBuilder.AddColumn<int>(
                name: "count",
                table: "likes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_likes_posts_PostId",
                table: "likes",
                column: "PostId",
                principalTable: "posts",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_likes_users_UserId",
                table: "likes",
                column: "UserId",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
