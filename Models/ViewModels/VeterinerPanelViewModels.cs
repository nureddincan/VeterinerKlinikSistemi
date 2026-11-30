using System.ComponentModel.DataAnnotations;
using VeterinerKlinikSistemi.Models.Entities;

namespace VeterinerKlinikSistemi.Models.ViewModels
{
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
}