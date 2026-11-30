using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikSistemi.Models.Entities
{
    public class AsiKaydi
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Aşı adı zorunludur.")]
        [StringLength(100)]
        public string AsiAdi { get; set; } = string.Empty;

        public DateOnly YapildigiTarih { get; set; }
        public DateOnly? SonrakiDozTarihi { get; set; }

        // true: Veteriner hekim tarafından eklendi (Klinik Onaylı)
        // false: Hayvan sahibi tarafından geçmiş beyanı olarak eklendi (Sahip Beyanı)
        public bool VeterinerOnayliMi { get; set; } = false;

        public int EvcilHayvanId { get; set; }
        public EvcilHayvan? EvcilHayvan { get; set; }
    }
}