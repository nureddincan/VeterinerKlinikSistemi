using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikSistemi.Models.Entities
{
    // Veteriner kliniği
    public class Klinik
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Klinik adı zorunludur.")]
        [StringLength(150)]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adres bilgisi zorunludur.")]
        [StringLength(300)]
        public string Adres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [StringLength(20)]
        public string Telefon { get; set; } = string.Empty;

        public TimeOnly AcilisSaati { get; set; } = new TimeOnly(9, 0);
        public TimeOnly KapanisSaati { get; set; } = new TimeOnly(18, 0);

        // Kliniği yöneten veteriner hesabı
        public string? SahipUserId { get; set; }
        public AppUser? Sahip { get; set; }

        public ICollection<Hizmet> Hizmetler { get; set; } = new List<Hizmet>();
        public ICollection<VeterinerHekim> VeterinerHekimler { get; set; } = new List<VeterinerHekim>();
    }
}