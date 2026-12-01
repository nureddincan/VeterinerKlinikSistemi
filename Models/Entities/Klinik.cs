using System.ComponentModel.DataAnnotations; // Doğrulama özniteliklerini kullanmak için gerekli namespace

namespace VeterinerKlinikSistemi.Models.Entities // Bu namespace altında Klinik sınıfını tanımlıyoruz
{
    public class Klinik
    {
        public int Id { get; set; } // Klinik tablosunun birincil anahtarını temsil eden Id özelliği

        [Required(ErrorMessage = "Klinik adı zorunludur.")]
        [StringLength(150)]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adres bilgisi zorunludur.")]
        [StringLength(300)]
        public string Adres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [StringLength(20)]
        public string Telefon { get; set; } = string.Empty;

        public TimeOnly AcilisSaati { get; set; } = new TimeOnly(9, 0); // Varsayılan açılış saati 09:00 olarak ayarlanmıştır.
        public TimeOnly KapanisSaati { get; set; } = new TimeOnly(18, 0); // Varsayılan kapanış saati 18:00 olarak ayarlanmıştır.

        // Kliniğin sahibi olan kullanıcının Identity Kimliği
        public string? SahipUserId { get; set; }
        public AppUser? Sahip { get; set; }

        public ICollection<Hizmet> Hizmetler { get; set; } = new List<Hizmet>(); // Klinik tarafından sunulan hizmetlerin listesi
        public ICollection<VeterinerHekim> VeterinerHekimler { get; set; } = new List<VeterinerHekim>(); // Klinikte çalışan veteriner hekimlerin listesi
    }
}