using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikSistemi.Models.DTOs
{
    // DTO'lar: API entity yerine yalnızca gerekli alanları döndürür
    public class KlinikApiDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Adres { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string AcilisSaati { get; set; } = string.Empty;
        public string KapanisSaati { get; set; } = string.Empty;
        public int HizmetSayisi { get; set; }
        public int HekimSayisi { get; set; }
        public List<HizmetOzetDto> Hizmetler { get; set; } = new();
    }

    public class HizmetOzetDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public int SureDakika { get; set; }
        public decimal Ucret { get; set; }
    }

    // Hekim listesi cevabı
    public class VeterinerApiDto
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string UzmanlikAlani { get; set; } = string.Empty;
        public int KlinikId { get; set; }
        public string KlinikAdi { get; set; } = string.Empty;
        public List<string> VerebildigiHizmetler { get; set; } = new();
        public List<string> CalismaGunleri { get; set; } = new();
    }

    // Randevu cevabı (saatler Türkiye saatiyle)
    public class RandevuApiDto
    {
        public int Id { get; set; }
        public string EvcilHayvanAdi { get; set; } = string.Empty;
        public string KlinikAdi { get; set; } = string.Empty;
        public string HizmetAdi { get; set; } = string.Empty;
        public string VeterinerHekim { get; set; } = string.Empty;
        public DateTime RandevuBaslangicYerel { get; set; }
        public DateTime RandevuBitisYerel { get; set; }
        public int SureDakika { get; set; }
        public decimal Ucret { get; set; }
        public string Durum { get; set; } = string.Empty;
        public string? MuayeneNotu { get; set; }
    }

    // POST /api/randevular isteğinin gövdesi
    public class RandevuOlusturApiRequest
    {
        [Required]
        public int EvcilHayvanId { get; set; }

        [Required]
        public int KlinikId { get; set; }

        [Required]
        public int HizmetId { get; set; }

        [Required]
        public int VeterinerHekimId { get; set; }

        [Required]
        public DateOnly Tarih { get; set; }

        [Required]
        public TimeOnly BaslangicSaati { get; set; }
    }

    // Klinik raporu cevabı
    public class KlinikRaporApiDto
    {
        public int KlinikId { get; set; }
        public string KlinikAdi { get; set; } = string.Empty;
        public int ToplamRandevuSayisi { get; set; }
        public int BekleyenSayisi { get; set; }
        public int OnaylananSayisi { get; set; }
        public int TamamlananSayisi { get; set; }
        public int IptalVeyaRedSayisi { get; set; }
        public decimal TamamlananToplamGelir { get; set; }
        public string? EnPopulerHizmet { get; set; }
    }
}