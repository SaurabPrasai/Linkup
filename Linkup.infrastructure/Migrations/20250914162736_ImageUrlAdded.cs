using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Linkup.infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ImageUrlAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "status",
                table: "users",
                newName: "image_url");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "image_url",
                table: "users",
                newName: "status");
        }
    }
}
