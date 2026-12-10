using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerKlinikSistemi.Models.Entities
{
    // Bir kliniğin sunduğu hizmet; süre ve ücret randevuda kullanılır
    public class Hizmet
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hizmet adı zorunludur.")]
        [StringLength(100)]
        public string Ad { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Aciklama { get; set; }

        [Range(5, 480, ErrorMessage = "Süre 5 ile 480 dakika arasında olmalıdır.")]
        public int SureDakika { get; set; }

        // Para için decimal kullanılır, yuvarlama hatası olmaz
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 100000, ErrorMessage = "Ücret 0'dan küçük olamaz.")]
        public decimal Ucret { get; set; }

        public int KlinikId { get; set; }
        public Klinik? Klinik { get; set; }

        public ICollection<VeterinerHekim> VeterinerHekimler { get; set; } = new List<VeterinerHekim>();
    }
}