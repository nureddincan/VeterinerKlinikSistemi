using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace VeterinerKlinikSistemi.Models.ViewModels
{
    // Hayvan ekleme ve düzenleme formu
    public class EvcilHayvanFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Evcil hayvan adı zorunludur.")]
        [StringLength(80)]
        [Display(Name = "Adı")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tür seçimi/bilgisi zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Tür (Örn: Kedi, Köpek, Kuş)")]
        public string Tur { get; set; } = string.Empty;

        [Required(ErrorMessage = "Irk bilgisi zorunludur.")]
        [StringLength(80)]
        [Display(Name = "Irk")]
        public string Irk { get; set; } = string.Empty;

        [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
        [Display(Name = "Doğum Tarihi")]
        public DateOnly DogumTarihi { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddYears(-1));

        [Required(ErrorMessage = "Kilo bilgisi zorunludur.")]
        [Range(0.05, 500, ErrorMessage = "Kilo 0.05 ile 500 kg arasında olmalıdır.")]
        [Display(Name = "Kilo (kg)")]
        public decimal Kilo { get; set; }

        [Display(Name = "Fotoğraf (İsteğe Bağlı)")]
        // Yüklenen fotoğraf dosyası
        public IFormFile? Fotograf { get; set; }

        public string? MevcutFotoUrl { get; set; }
    }

    // Üyenin geçmiş aşı girişi
    public class GecmisAsiBeyaniViewModel
    {
        public int EvcilHayvanId { get; set; }

        [Required(ErrorMessage = "Aşı adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Aşı Adı")]
        public string AsiAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yapıldığı tarih zorunludur.")]
        [Display(Name = "Yapıldığı Tarih")]
        public DateOnly YapildigiTarih { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    }

    // Hekimin muayenede girdiği aşı
    public class AsiKaydiEkleViewModel
    {
        public int EvcilHayvanId { get; set; }

        [Required(ErrorMessage = "Aşı adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Aşı Adı")]
        public string AsiAdi { get; set; } = string.Empty;

        [BindRequired]
        [Required(ErrorMessage = "Yapıldığı tarih zorunludur.")]
        [Display(Name = "Yapıldığı Tarih")]
        public DateOnly YapildigiTarih { get; set; } = DateOnly.FromDateTime(DateTime.Today);

        [Display(Name = "Sonraki Doz Tarihi")]
        public DateOnly? SonrakiDozTarihi { get; set; }
    }

    // Düzenleme formları ekleme formundan miras alır
    public class AsiBeyaniDuzenleViewModel : GecmisAsiBeyaniViewModel
    {
        public int Id { get; set; }
        public string HayvanAdi { get; set; } = string.Empty;
    }

    public class AsiKaydiDuzenleViewModel : AsiKaydiEkleViewModel
    {
        public int Id { get; set; }
        public int RandevuId { get; set; }
        public string HayvanAdi { get; set; } = string.Empty;
    }
}