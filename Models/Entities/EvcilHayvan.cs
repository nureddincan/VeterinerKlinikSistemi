using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerKlinikSistemi.Models.Entities
{
    public class EvcilHayvan
    {
        public int Id { get; set; } // EvcilHayvan tablosunun birincil anahtarını temsil eden Id özelliği

        [Required(ErrorMessage = "Evcil hayvan adı zorunludur.")]
        [StringLength(80)]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tür bilgisi zorunludur.")]
        [StringLength(50)]
        public string Tur { get; set; } = string.Empty; // Örn: Kedi, Köpek, Kuş

        [Required(ErrorMessage = "Irk bilgisi zorunludur.")]
        [StringLength(80)]
        public string Irk { get; set; } = string.Empty;

        public DateOnly DogumTarihi { get; set; }

        [Column(TypeName = "decimal(6,2)")] // Toplam 6 basamak, virgülden sonra 2 basamak tutar.
        [Range(0.05, 500, ErrorMessage = "Geçerli bir kilo giriniz.")] // Kilo 0.05 kg ile 500 kg arasında olmalıdır.
        public decimal Kilo { get; set; }

        [StringLength(300)]
        public string? FotoUrl { get; set; } // İsteğe bağlı fotoğraf yolu

        // Hayvan sahibinin Identity kullanıcı kimliği
        [Required]
        public string SahipId { get; set; } = string.Empty;
        public AppUser? Sahip { get; set; }

        public ICollection<AsiKaydi> AsiKayitlari { get; set; } = new List<AsiKaydi>();
        public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
    }
}