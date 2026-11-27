using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerKlinikSistemi.Models.Entities
{
    public class Hizmet
    {
        public int Id { get; set; } // Hizmet tablosunun birincil anahtarını temsil eden Id özelliği

        [Required(ErrorMessage = "Hizmet adı zorunludur.")]
        [StringLength(100)]
        public string Ad { get; set; } = string.Empty; // Örn: Genel Muayene, Aşı, Kısırlaştırma

        [StringLength(500)]
        public string? Aciklama { get; set; } // Hizmet hakkında detaylı açıklama (opsiyonel)

        // Randevu çakışma hesabında kullanılacak işlem süresi
        [Range(5, 480, ErrorMessage = "Süre 5 ile 480 dakika arasında olmalıdır.")]
        public int SureDakika { get; set; }

        [Column(TypeName = "decimal(18,2)")] // Veritabanında decimal tipinde saklanacak ve 2 ondalık basamaklı olacak şekilde ayarlanmıştır.
        [Range(0, 100000, ErrorMessage = "Ücret 0'dan küçük olamaz.")]
        public decimal Ucret { get; set; }

        public int KlinikId { get; set; } // Bu hizmetin ait olduğu klinik için yabancı anahtar
        public Klinik? Klinik { get; set; } // Bu hizmetin ait olduğu klinik (Klinik tablosu ile ilişki)

        // Bu hizmeti verebilen veteriner hekimler (Çoka-çok ilişki)
        public ICollection<VeterinerHekim> VeterinerHekimler { get; set; } = new List<VeterinerHekim>();
    }
}