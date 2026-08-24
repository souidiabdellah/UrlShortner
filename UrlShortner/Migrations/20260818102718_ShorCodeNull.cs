using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UrlShortner.Migrations
{
    /// <inheritdoc />
    public partial class ShorCodeNull : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ShortUrl_ShortCode",
                table: "ShortUrl");

            migrationBuilder.AlterColumn<string>(
                name: "ShortCode",
                table: "ShortUrl",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.CreateIndex(
                name: "IX_ShortUrl_ShortCode",
                table: "ShortUrl",
                column: "ShortCode",
                unique: true,
                filter: "[ShortCode] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ShortUrl_ShortCode",
                table: "ShortUrl");

            migrationBuilder.AlterColumn<string>(
                name: "ShortCode",
                table: "ShortUrl",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ShortUrl_ShortCode",
                table: "ShortUrl",
                column: "ShortCode",
                unique: true);
        }
    }
}
