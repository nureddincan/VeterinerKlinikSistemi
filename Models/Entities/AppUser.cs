using Microsoft.AspNetCore.Identity; // IdentityUser sınıfını kullanabilmek için gerekli namespace
using System.ComponentModel.DataAnnotations; // Veri doğrulama ve model özellikleri için gerekli namespace
using System.ComponentModel.DataAnnotations.Schema; // Veritabanı sütunları ve ilişkiler için gerekli namespace

namespace VeterinerKlinikSistemi.Models.Entities
{
    // Sistemdeki tüm kullanıcıları (Admin, Veteriner, Üye) temsil eden temel kullanıcı sınıfı
    public class AppUser : IdentityUser
    {
        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        [StringLength(50)]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad alanı zorunludur.")]
        [StringLength(50)]
        public string Soyad { get; set; } = string.Empty;

        // Veritabanında sütun oluşturmadan tam adı kolayca göstermek için yardımcı özellik
        [NotMapped] // Bu özellik veritabanında bir sütun olarak oluşturulmaz, sadece uygulama içinde kullanılır.
        public string TamAd => $"{Ad} {Soyad}"; // Kullanıcının tam adını döndüren yardımcı özellik

        // Hayvan sahibinin sahip olduğu evcil hayvanlar
        public ICollection<EvcilHayvan> EvcilHayvanlar { get; set; } = new List<EvcilHayvan>();

        // Kullanıcı "Veteriner" rolündeyse bağlı olduğu hekim profili
        public VeterinerHekim? VeterinerProfili { get; set; }
    }
}