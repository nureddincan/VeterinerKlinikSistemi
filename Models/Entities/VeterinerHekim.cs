using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerKlinikSistemi.Models.Entities
{
    public class VeterinerHekim
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hekim adı zorunludur.")]
        [StringLength(50)]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Hekim soyadı zorunludur.")]
        [StringLength(50)]
        public string Soyad { get; set; } = string.Empty;

        [NotMapped] // Bu özellik veritabanında saklanmayacak, sadece uygulama içinde kullanılacak
        public string TamAd => $"{Ad} {Soyad}";

        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        [StringLength(150)] // Uzmanlık alanı için maksimum karakter uzunluğu 150 olarak ayarlanmıştır.
        public string UzmanlikAlani { get; set; } = string.Empty; // Örn: Küçük Hayvan, Cerrahi, Egzotik

        // Hekimin sisteme giriş yapabilmesi için Identity kullanıcı bağlantısı
        [Required]
        public string AppUserId { get; set; } = string.Empty; // Identity kullanıcı tablosundaki Id ile ilişkilendirilecek
        public AppUser? AppUser { get; set; }

        public int KlinikId { get; set; } // Bu veteriner hekimin çalıştığı klinik için yabancı anahtar
        public Klinik? Klinik { get; set; }
        public ICollection<Hizmet> VerebildigiHizmetler { get; set; } = new List<Hizmet>();
        public ICollection<HekimMusaitlik> MusaitlikSaatleri { get; set; } = new List<HekimMusaitlik>();
        public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
    }
}