using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerKlinikSistemi.Models.Entities
{
    // Identity kullanıcısına ad ve soyad eklenmiş hali
    public class AppUser : IdentityUser
    {
        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        [StringLength(50)]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad alanı zorunludur.")]
        [StringLength(50)]
        public string Soyad { get; set; } = string.Empty;

        // Veritabanında sütunu yok, Ad ve Soyad'dan hesaplanır
        [NotMapped]
        public string TamAd => $"{Ad} {Soyad}";

        // Navigation property'ler: üyenin hayvanları ve varsa hekim profili
        public ICollection<EvcilHayvan> EvcilHayvanlar { get; set; } = new List<EvcilHayvan>();

        public VeterinerHekim? VeterinerProfili { get; set; }
    }
}