using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using VeterinerKlinikSistemi.Data;

namespace VeterinerKlinikSistemi.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20261209090000_RandevuCakismaKisiti")]
    public partial class RandevuCakismaKisiti : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Durum 0: Bekliyor, durum 1: Onaylandi. [) bitiş anını aralığın dışında tutar.
            migrationBuilder.Sql("""
                CREATE EXTENSION IF NOT EXISTS btree_gist;

                ALTER TABLE "Randevular"
                ADD CONSTRAINT "EX_Randevular_Hekim_AktifSaatAraligi"
                EXCLUDE USING gist (
                    "VeterinerHekimId" WITH =,
                    tstzrange("RandevuBaslangic", "RandevuBitis", '[)') WITH &&
                ) WHERE ("Durum" IN (0, 1));
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // btree_gist başka kısıtlar tarafından da kullanılabilir.
            migrationBuilder.Sql("""
                ALTER TABLE "Randevular"
                DROP CONSTRAINT "EX_Randevular_Hekim_AktifSaatAraligi";
                """);
        }
    }
}
