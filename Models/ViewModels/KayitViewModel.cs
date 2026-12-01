using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikSistemi.Models.ViewModels
{
    public class KayitViewModel
    {
        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
        [Display(Name = "Ad")]
        public string Ad { get; set; } = string.Empty; // Ad alanı için gerekli doğrulama ve görüntüleme özelliklerini belirler. Bu, kullanıcıdan ad bilgisini alırken geçerli bir değer girilmesini sağlar ve kullanıcıya uygun hata mesajları gösterir. string.Empty ile başlatılır, yani başlangıçta boş bir değer atanır.

        [Required(ErrorMessage = "Soyad alanı zorunludur.")]
        [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
        [Display(Name = "Soyad")]
        public string Soyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        [Display(Name = "E-posta Adresi")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")] // Telefon numarası alanı için gerekli doğrulama ve görüntüleme özelliklerini belirler. Bu, kullanıcıdan telefon numarası alırken geçerli bir değer girilmesini sağlar ve kullanıcıya uygun hata mesajları gösterir. string.Empty ile başlatılır, yani başlangıçta boş bir değer atanır.
        [Display(Name = "Telefon Numarası")]
        public string Telefon { get; set; } = string.Empty;

        [Required(ErrorMessage = "Parola zorunludur.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Parola en az 3 karakter olmalıdır.")]
        [DataType(DataType.Password)]
        [Display(Name = "Parola")]
        public string Parola { get; set; } = string.Empty;

        [Required(ErrorMessage = "Parola tekrarı zorunludur.")]
        [DataType(DataType.Password)]
        [Display(Name = "Parola Tekrar")]
        [Compare("Parola", ErrorMessage = "Girilen parolalar birbiriyle eşleşmiyor.")] // Parola tekrarı alanı için gerekli doğrulama ve görüntüleme özelliklerini belirler. Bu, kullanıcıdan parola tekrarı alırken geçerli bir değer girilmesini sağlar ve kullanıcıya uygun hata mesajları gösterir. string.Empty ile başlatılır, yani başlangıçta boş bir değer atanır. Compare attribute'u, Parola alanıyla eşleşip eşleşmediğini kontrol eder ve eşleşmiyorsa kullanıcıya hata mesajı gösterir.
        public string ParolaTekrar { get; set; } = string.Empty;

        public string? DavetToken { get; set; }
    }
}