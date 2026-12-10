using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerKlinikSistemi.Models.Entities
{
    // Üyeye ait evcil hayvan
    public class EvcilHayvan
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Evcil hayvan adı zorunludur.")]
        [StringLength(80)]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tür bilgisi zorunludur.")]
        [StringLength(50)]
        public string Tur { get; set; } = string.Empty;

        [Required(ErrorMessage = "Irk bilgisi zorunludur.")]
        [StringLength(80)]
        public string Irk { get; set; } = string.Empty;

        public DateOnly DogumTarihi { get; set; }

        [Column(TypeName = "decimal(6,2)")]
        [Range(0.05, 500, ErrorMessage = "Geçerli bir kilo giriniz.")]
        public decimal Kilo { get; set; }

        [StringLength(300)]
        // Fotoğrafın kendisi değil dosya yolu saklanır
        public string? FotoUrl { get; set; }

        // Sahip (AppUser) yabancı anahtarı
        [Required]
        public string SahipId { get; set; } = string.Empty;
        public AppUser? Sahip { get; set; }

        public ICollection<AsiKaydi> AsiKayitlari { get; set; } = new List<AsiKaydi>();
        public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
    }
}