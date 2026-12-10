using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerKlinikSistemi.Models.Entities
{
    // Randevunun yaşam döngüsü
    public enum RandevuDurumu
    {
        Bekliyor = 0,
        Onaylandi = 1,
        Reddedildi = 2,
        Tamamlandi = 3,
        IptalEdildi = 4
    }

    public class Randevu
    {
        // PostgreSQL'deki çakışma engelleme kısıtının adı
        internal const string CakismaKisitiAdi = "EX_Randevular_Hekim_AktifSaatAraligi";

        public int Id { get; set; }

        // Tarih ve saatler UTC olarak saklanır
        public DateTime RandevuBaslangic { get; set; }
        public DateTime RandevuBitis { get; set; }

        public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;

        // Ücret ve süre randevuya kopyalanır, hizmet değişse de eski kayıt aynı kalır
        [Column(TypeName = "decimal(18,2)")]
        public decimal Ucret { get; set; }
        public int SureDakika { get; set; }

        [StringLength(1000)]
        public string? MuayeneNotu { get; set; }

        public int EvcilHayvanId { get; set; }
        public EvcilHayvan? EvcilHayvan { get; set; }

        public int HizmetId { get; set; }
        public Hizmet? Hizmet { get; set; }

        public int VeterinerHekimId { get; set; }
        public VeterinerHekim? VeterinerHekim { get; set; }
    }
}
