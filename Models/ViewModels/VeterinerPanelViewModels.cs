using System.ComponentModel.DataAnnotations;
using VeterinerKlinikSistemi.Models.Entities;

namespace VeterinerKlinikSistemi.Models.ViewModels
{
    // Hekim panelindeki randevu satırı
    public class VeterinerRandevuListeItemViewModel
    {
        public int RandevuId { get; set; }
        public DateTime RandevuBaslangicUtc { get; set; }
        public DateTime RandevuBitisUtc { get; set; }
        public int SureDakika { get; set; }
        public decimal Ucret { get; set; }
        public RandevuDurumu Durum { get; set; }
        public string? MuayeneNotu { get; set; }

        public int EvcilHayvanId { get; set; }
        public string HayvanAdi { get; set; } = string.Empty;
        public string HayvanTurIrk { get; set; } = string.Empty;

        public string SahipAdSoyad { get; set; } = string.Empty;
        public string SahipEmail { get; set; } = string.Empty;
        public string? SahipTelefon { get; set; }

        public string HizmetAdi { get; set; } = string.Empty;
    }

    // Muayene ekranı: randevu, hayvan ve aşı geçmişi
    public class VeterinerRandevuDetayViewModel
    {
        public int RandevuId { get; set; }
        public DateTime RandevuBaslangicUtc { get; set; }
        public DateTime RandevuBitisUtc { get; set; }
        public int SureDakika { get; set; }
        public decimal Ucret { get; set; }
        public RandevuDurumu Durum { get; set; }

        public int EvcilHayvanId { get; set; }
        public string HayvanAdi { get; set; } = string.Empty;
        public string HayvanTur { get; set; } = string.Empty;
        public string HayvanIrk { get; set; } = string.Empty;
        public DateOnly DogumTarihi { get; set; }
        public decimal Kilo { get; set; }
        public string? FotoUrl { get; set; }

        public string SahipAdSoyad { get; set; } = string.Empty;
        public string SahipEmail { get; set; } = string.Empty;
        public string? SahipTelefon { get; set; }

        public string KlinikAdi { get; set; } = string.Empty;
        public string HizmetAdi { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Muayene notu en fazla 1000 karakter olabilir.")]
        [Display(Name = "Muayene Notu ve Teşhis")]
        public string? MuayeneNotu { get; set; }

        public List<AsiKaydi> AsiGecmisi { get; set; } = new();
        public AsiKaydiEkleViewModel YeniAsiFormu { get; set; } = new();
    }

    // Klinik sahibinin ayar sayfası
    public class KlinikSahibiAyarlarViewModel
    {
        public Klinik Klinik { get; set; } = new();
        public string SahipUserId { get; set; } = string.Empty;
        public List<Hizmet> Hizmetler { get; set; } = new();
        public List<VeterinerHekim> Hekimler { get; set; } = new();
        public List<KlinikDavet> BekleyenDavetler { get; set; } = new();
    }

    // Hekim davet formu
    public class KlinikDavetOlusturViewModel
    {
        [Required(ErrorMessage = "Hekimin e-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        [Display(Name = "Davet Edilecek Hekimin E-posta Adresi")]
        public string DavetEdilenEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        [StringLength(150)]
        [Display(Name = "Uzmanlık Alanı")]
        public string UzmanlikAlani { get; set; } = string.Empty;

        [Display(Name = "Verebileceği Hizmetler")]
        public List<int> SeciliHizmetIdler { get; set; } = new();

        public List<GunlukMusaitlikItem> CalismaSaatleri { get; set; } =
            VeterinerOlusturViewModel.VarsayilanHaftalikProgram();
    }

    // Davet kabul sayfasında gösterilen bilgiler
    public class DavetOnayViewModel
    {
        public string Token { get; set; } = string.Empty;
        public string KlinikAdi { get; set; } = string.Empty;
        public string KlinikAdres { get; set; } = string.Empty;
        public string DavetEdilenEmail { get; set; } = string.Empty;
        public string UzmanlikAlani { get; set; } = string.Empty;
        public DateTime SonGecerlilikTarihiUtc { get; set; }
        public List<string> HizmetAdlari { get; set; } = new();
    }
}