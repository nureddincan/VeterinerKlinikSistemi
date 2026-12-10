using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikSistemi.Models.ViewModels
{
    // Randevu alma formu
    public class RandevuOlusturViewModel
    {
        [Required(ErrorMessage = "Evcil hayvan seçimi zorunludur.")]
        [Display(Name = "Evcil Hayvanınız")]
        public int EvcilHayvanId { get; set; }

        [Required(ErrorMessage = "Klinik seçimi zorunludur.")]
        [Display(Name = "Klinik")]
        public int KlinikId { get; set; }

        [Required(ErrorMessage = "Hizmet seçimi zorunludur.")]
        [Display(Name = "Hizmet / İşlem")]
        public int HizmetId { get; set; }

        [Required(ErrorMessage = "Veteriner hekim seçimi zorunludur.")]
        [Display(Name = "Veteriner Hekim")]
        public int VeterinerHekimId { get; set; }

        [Required(ErrorMessage = "Randevu tarihi zorunludur.")]
        [Display(Name = "Randevu Tarihi")]
        public DateOnly Tarih { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

        [Required(ErrorMessage = "Randevu saati seçimi zorunludur.")]
        [Display(Name = "Randevu Saati")]
        public TimeOnly BaslangicSaati { get; set; }
    }

    // Randevu erteleme formu
    public class RandevuDuzenleViewModel : RandevuOlusturViewModel
    {
        public int Id { get; set; }
    }

    // Randevu saati seçeneği
    public class UygunSaatSlotDto
    {
        public string Baslangic { get; set; } = string.Empty;
        public string Bitis { get; set; } = string.Empty;
        public bool MusaitMi { get; set; }
    }
}