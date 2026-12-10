using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikSistemi.Models.Entities
{
    // Bir hayvana yapılan aşı
    public class AsiKaydi
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Aşı adı zorunludur.")]
        [StringLength(100)]
        public string AsiAdi { get; set; } = string.Empty;

        public DateOnly YapildigiTarih { get; set; }
        public DateOnly? SonrakiDozTarihi { get; set; }

        // Hekimin onayladığı kayıt ile üyenin kendi girdiğini ayırır
        public bool VeterinerOnayliMi { get; set; } = false;

        public int EvcilHayvanId { get; set; }
        public EvcilHayvan? EvcilHayvan { get; set; }
    }
}