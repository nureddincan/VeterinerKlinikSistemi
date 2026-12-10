using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerKlinikSistemi.Models.Entities
{
    // Veteriner hekim profili; giriş hesabı AppUser'dadır
    public class VeterinerHekim
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hekim adı zorunludur.")]
        [StringLength(50)]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Hekim soyadı zorunludur.")]
        [StringLength(50)]
        public string Soyad { get; set; } = string.Empty;

        [NotMapped]
        public string TamAd => $"{Ad} {Soyad}";

        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        [StringLength(150)]
        public string UzmanlikAlani { get; set; } = string.Empty;

        [Required]
        public string AppUserId { get; set; } = string.Empty;
        public AppUser? AppUser { get; set; }

        public int KlinikId { get; set; }
        public Klinik? Klinik { get; set; }
        // Hekimin verebildiği hizmetler (çoka çok)
        public ICollection<Hizmet> VerebildigiHizmetler { get; set; } = new List<Hizmet>();
        public ICollection<HekimMusaitlik> MusaitlikSaatleri { get; set; } = new List<HekimMusaitlik>();
        public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
    }
}