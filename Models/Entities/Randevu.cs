using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerKlinikSistemi.Models.Entities
{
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
        public int Id { get; set; }

        // PostgreSQL timestamptz uyumluluğu için UTC olarak saklanır
        public DateTime RandevuBaslangic { get; set; }
        public DateTime RandevuBitis { get; set; }

        public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;

        // Randevu oluşturulduğu andaki hizmet ücreti ve süresi sabitlenir
        [Column(TypeName = "decimal(18,2)")]
        public decimal Ucret { get; set; }
        public int SureDakika { get; set; }

        // Tamamlanan randevular için veteriner hekimin gireceği muayene notu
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