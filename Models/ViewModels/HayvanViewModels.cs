using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace VeterinerKlinikSistemi.Models.ViewModels
{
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
        public IFormFile? Fotograf { get; set; }

        public string? MevcutFotoUrl { get; set; }
    }

    // Hayvan sahibinin yalnızca geçmiş aşılarını beyan etmesi için (Sonraki doz alanı bulunmaz)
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

    // Veteriner hekimin klinik muayenesi sonrası gireceği resmi aşı kaydı için
    public class AsiKaydiEkleViewModel
    {
        public int EvcilHayvanId { get; set; }

        [Required(ErrorMessage = "Aşı adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Aşı Adı")]
        public string AsiAdi { get; set; } = string.Empty;

        [BindRequired] // Bu alanın model bağlaması sırasında zorunlu olmasını sağlar. Eğer bu alan boş bırakılırsa, model bağlaması başarısız olur ve hata mesajı döndürülür.
        [Required(ErrorMessage = "Yapıldığı tarih zorunludur.")]
        [Display(Name = "Yapıldığı Tarih")]
        public DateOnly YapildigiTarih { get; set; } = DateOnly.FromDateTime(DateTime.Today);

        [Display(Name = "Sonraki Doz Tarihi")]
        public DateOnly? SonrakiDozTarihi { get; set; }
    }

    // Hayvan sahibinin kendi "Sahip Beyanı" aşı kaydını düzenlemesi için
    public class AsiBeyaniDuzenleViewModel : GecmisAsiBeyaniViewModel
    {
        public int Id { get; set; } // Düzenlenen aşı kaydının ID'si
        public string HayvanAdi { get; set; } = string.Empty; // Yalnızca ekranda göstermek için
    }

    // Veteriner hekimin randevu üzerinden "Klinik Onaylı" aşı kaydını düzenlemesi için
    public class AsiKaydiDuzenleViewModel : AsiKaydiEkleViewModel
    {
        public int Id { get; set; } // Düzenlenen aşı kaydının ID'si
        public int RandevuId { get; set; } // Yetki kontrolü randevu üzerinden yapılır (IDOR koruması)
        public string HayvanAdi { get; set; } = string.Empty; // Yalnızca ekranda göstermek için
    }
}