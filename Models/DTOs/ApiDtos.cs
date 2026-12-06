using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikSistemi.Models.DTOs
{
    public class KlinikApiDto // Klinik bilgilerini temsil eden DTO
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Adres { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string AcilisSaati { get; set; } = string.Empty;
        public string KapanisSaati { get; set; } = string.Empty;
        public int HizmetSayisi { get; set; }
        public int HekimSayisi { get; set; }
        public List<HizmetOzetDto> Hizmetler { get; set; } = new(); // Klinik hizmetlerini temsil eden özet DTO listesi
    }

    public class HizmetOzetDto // Klinik hizmetlerini temsil eden özet DTO
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public int SureDakika { get; set; }
        public decimal Ucret { get; set; }
    }

    public class VeterinerApiDto // Veteriner hekim bilgilerini temsil eden DTO
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string UzmanlikAlani { get; set; } = string.Empty;
        public int KlinikId { get; set; }
        public string KlinikAdi { get; set; } = string.Empty;
        public List<string> VerebildigiHizmetler { get; set; } = new();
        public List<string> CalismaGunleri { get; set; } = new();
    }

    public class RandevuApiDto // Randevu bilgilerini temsil eden DTO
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

    public class RandevuOlusturApiRequest // Randevu oluşturma isteğini temsil eden DTO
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

    public class KlinikRaporApiDto // Klinik rapor bilgilerini temsil eden DTO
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