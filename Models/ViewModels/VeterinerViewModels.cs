using System.ComponentModel.DataAnnotations; // Veri doğrulama ve model özelliklerini kullanmak için gerekli olan namespace'i ekler. Bu, model sınıflarında [Required], [StringLength], [EmailAddress] gibi veri doğrulama özniteliklerini kullanmamızı sağlar.

namespace VeterinerKlinikSistemi.Models.ViewModels
{
    public class GunlukMusaitlikItem
    {
        public DayOfWeek Gun { get; set; } // Haftanın gününü temsil eden bir enum türüdür. DayOfWeek enum'u, haftanın günlerini (Pazartesi, Salı, Çarşamba, Perşembe, Cuma, Cumartesi, Pazar) temsil eder ve bu sayede hangi günün temsil edildiğini belirlemek için kullanılır.
        public string GunAdi { get; set; } = string.Empty; // Günün adını temsil eden bir string türüdür. Bu, kullanıcı arayüzünde günün adını göstermek için kullanılır. Başlangıçta boş bir string ile başlatılır.
        public bool CalisiyorMu { get; set; } // Veteriner hekimin o gün çalışıp çalışmadığını belirten bir boolean türüdür. true ise veteriner o gün çalışıyor, false ise çalışmıyor demektir.
        public TimeOnly BaslangicSaati { get; set; } = new TimeOnly(9, 0); // Veteriner hekimin o gün için çalışma başlangıç saatini temsil eden bir TimeOnly türüdür. TimeOnly, sadece saat ve dakika bilgisi tutar. Başlangıçta 09:00 olarak ayarlanmıştır.
        public TimeOnly BitisSaati { get; set; } = new TimeOnly(17, 0); // Veteriner hekimin o gün için çalışma bitiş saatini temsil eden bir TimeOnly türüdür. TimeOnly, sadece saat ve dakika bilgisi tutar. Başlangıçta 17:00 olarak ayarlanmıştır.
    }

    public class VeterinerOlusturViewModel
    {
        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Ad")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad alanı zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Soyad")]
        public string Soyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        [Display(Name = "Kurumsal E-posta (Giriş İçin)")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Parola zorunludur.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Parola en az 3 karakter olmalıdır.")]
        [DataType(DataType.Password)]
        [Display(Name = "Geçici Parola")]
        public string Parola { get; set; } = "sau";

        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        [StringLength(150)]
        [Display(Name = "Uzmanlık Alanı")]
        public string UzmanlikAlani { get; set; } = string.Empty;

        [Required(ErrorMessage = "Klinik seçimi zorunludur.")]
        [Display(Name = "Görev Yapacağı Klinik")]
        public int KlinikId { get; set; }

        [Display(Name = "Verebildiği Hizmetler")]
        public List<int> SeciliHizmetIdler { get; set; } = new();

        public List<GunlukMusaitlikItem> CalismaSaatleri { get; set; } = VarsayilanHaftalikProgram();

        public static List<GunlukMusaitlikItem> VarsayilanHaftalikProgram()
        {
            return new List<GunlukMusaitlikItem>
            {
                new() { Gun = DayOfWeek.Monday, GunAdi = "Pazartesi", CalisiyorMu = true },
                new() { Gun = DayOfWeek.Tuesday, GunAdi = "Salı", CalisiyorMu = true },
                new() { Gun = DayOfWeek.Wednesday, GunAdi = "Çarşamba", CalisiyorMu = true },
                new() { Gun = DayOfWeek.Thursday, GunAdi = "Perşembe", CalisiyorMu = true },
                new() { Gun = DayOfWeek.Friday, GunAdi = "Cuma", CalisiyorMu = true },
                new() { Gun = DayOfWeek.Saturday, GunAdi = "Cumartesi", CalisiyorMu = false },
                new() { Gun = DayOfWeek.Sunday, GunAdi = "Pazar", CalisiyorMu = false }
            };
        }
    }

    public class VeterinerDuzenleViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Ad")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad alanı zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Soyad")]
        public string Soyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        [StringLength(150)]
        [Display(Name = "Uzmanlık Alanı")]
        public string UzmanlikAlani { get; set; } = string.Empty;

        [Required(ErrorMessage = "Klinik seçimi zorunludur.")]
        [Display(Name = "Görev Yapacağı Klinik")]
        public int KlinikId { get; set; }

        [Display(Name = "Verebildiği Hizmetler")]
        public List<int> SeciliHizmetIdler { get; set; } = new();

        public List<GunlukMusaitlikItem> CalismaSaatleri { get; set; } = new();
    }
}