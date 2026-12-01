using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikSistemi.Models.Entities
{
    public enum DavetDurumu
    {
        Bekliyor = 0,
        KabulEdildi = 1,
        IptalEdildi = 2
    }

    public class KlinikDavet
    {
        public int Id { get; set; }

        [Required]
        [StringLength(64)]
        public string Token { get; set; } = Guid.NewGuid().ToString("N");

        public int KlinikId { get; set; }
        public Klinik? Klinik { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string DavetEdilenEmail { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string UzmanlikAlani { get; set; } = string.Empty;

        // Seçilen hizmet ID'leri ve haftalık çalışma programı JSON olarak saklanır
        public string SeciliHizmetIdlerJson { get; set; } = "[]";
        public string CalismaSaatleriJson { get; set; } = "[]";

        public DavetDurumu Durum { get; set; } = DavetDurumu.Bekliyor;

        public DateTime OlusturulmaTarihiUtc { get; set; } = DateTime.UtcNow;
        public DateTime SonGecerlilikTarihiUtc { get; set; } = DateTime.UtcNow.AddDays(7);

        [Required]
        public string DavetEdenUserId { get; set; } = string.Empty;
    }
}