using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace VeterinerKlinikSistemi.Migrations
{
    /// <inheritdoc />
    public partial class KlinikDavetSistemiEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KlinikDavetler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Token = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    KlinikId = table.Column<int>(type: "integer", nullable: false),
                    DavetEdilenEmail = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    UzmanlikAlani = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    SeciliHizmetIdlerJson = table.Column<string>(type: "text", nullable: false),
                    CalismaSaatleriJson = table.Column<string>(type: "text", nullable: false),
                    Durum = table.Column<int>(type: "integer", nullable: false),
                    OlusturulmaTarihiUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    SonGecerlilikTarihiUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DavetEdenUserId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KlinikDavetler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KlinikDavetler_Klinikler_KlinikId",
                        column: x => x.KlinikId,
                        principalTable: "Klinikler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_KlinikDavetler_KlinikId",
                table: "KlinikDavetler",
                column: "KlinikId");

            migrationBuilder.CreateIndex(
                name: "IX_KlinikDavetler_Token",
                table: "KlinikDavetler",
                column: "Token",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KlinikDavetler");
        }
    }
}
