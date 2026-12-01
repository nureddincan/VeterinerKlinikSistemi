using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinerKlinikSistemi.Migrations
{
    /// <inheritdoc />
    public partial class KlinikSahibiEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SahipUserId",
                table: "Klinikler",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Klinikler_SahipUserId",
                table: "Klinikler",
                column: "SahipUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Klinikler_AspNetUsers_SahipUserId",
                table: "Klinikler",
                column: "SahipUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Klinikler_AspNetUsers_SahipUserId",
                table: "Klinikler");

            migrationBuilder.DropIndex(
                name: "IX_Klinikler_SahipUserId",
                table: "Klinikler");

            migrationBuilder.DropColumn(
                name: "SahipUserId",
                table: "Klinikler");
        }
    }
}
