using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikSistemi.Models.Entities
{
    // Davetin durumu
    public enum DavetDurumu
    {
        Bekliyor = 0,
        KabulEdildi = 1,
        IptalEdildi = 2
    }

    // Klinik sahibinin başka bir hekime gönderdiği davet
    public class KlinikDavet
    {
        public int Id { get; set; }

        [Required]
        [StringLength(64)]
        // Davet bağlantısındaki tahmin edilemeyen kod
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

        // Seçilen hizmetler ve saatler davet kabul edilene kadar JSON olarak tutulur
        public string SeciliHizmetIdlerJson { get; set; } = "[]";
        public string CalismaSaatleriJson { get; set; } = "[]";

        public DavetDurumu Durum { get; set; } = DavetDurumu.Bekliyor;

        public DateTime OlusturulmaTarihiUtc { get; set; } = DateTime.UtcNow;
        // Davet 7 gün geçerli
        public DateTime SonGecerlilikTarihiUtc { get; set; } = DateTime.UtcNow.AddDays(7);

        [Required]
        public string DavetEdenUserId { get; set; } = string.Empty;
    }
}