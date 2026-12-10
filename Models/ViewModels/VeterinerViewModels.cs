using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikSistemi.Models.ViewModels
{
    // Haftalık programda tek bir gün
    public class GunlukMusaitlikItem
    {
        public DayOfWeek Gun { get; set; }
        public string GunAdi { get; set; } = string.Empty;
        public bool CalisiyorMu { get; set; }
        public TimeOnly BaslangicSaati { get; set; } = new TimeOnly(9, 0);
        public TimeOnly BitisSaati { get; set; } = new TimeOnly(17, 0);
    }

    // Admin'in hekim ekleme formu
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

        // Yeni hekim formu hafta içi seçili gelir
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

    // Hekim düzenleme formu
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