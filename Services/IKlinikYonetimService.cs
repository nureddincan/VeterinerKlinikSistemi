using VeterinerKlinikSistemi.Models.Entities; // Varlıklarla ilgili sınıfları içerir
using VeterinerKlinikSistemi.Models.ViewModels; // View modelleri içerir

namespace VeterinerKlinikSistemi.Services // Servisler için bir namespace tanımlar
{
    public interface IKlinikYonetimService // Klinik yönetimi ile ilgili işlemleri tanımlar
    {
        // Klinik İşlemleri
        Task<List<Klinik>> TumKlinikleriGetirAsync(); // Tüm klinikleri getirir
        Task<Klinik?> KlinikGetirAsync(int id); // Belirli bir klinik getirir. Neden Task?: Asenkron işlemler için Task kullanılır, böylece UI thread'i bloklanmaz ve performans artar.
        // Task, henüz bitmemiş olabilecek bir işi temsil eder. Metot hemen döner ve "sonuç sonra hazır olacak" der. Task<T> ise bitince T türünde bir sonuç verecek işi temsil eder.
        // Task<List<Klinik>>: iş bitince List<Klinik> döner.
        // Task<Klinik?>: iş bitince Klinik döner; kayıt yoksa null olabilir (?).
        Task<(bool Basarili, string Mesaj)> KlinikEkleAsync(Klinik klinik); // Klinik ekler ve işlem sonucunu döner.
        Task<(bool Basarili, string Mesaj)> KlinikGuncelleAsync(Klinik klinik); // Klinik günceller ve işlem sonucunu döner.
        Task<(bool Basarili, string Mesaj)> KlinikSilAsync(int id); // Klinik siler ve işlem sonucunu döner.

        // Hizmet İşlemleri
        Task<List<Hizmet>> TumHizmetleriGetirAsync(int? klinikId = null); // Tüm hizmetleri getirir, opsiyonel olarak klinikId ile filtrelenebilir.
        Task<Hizmet?> HizmetGetirAsync(int id); // Belirli bir hizmet getirir.
        Task<(bool Basarili, string Mesaj)> HizmetEkleAsync(Hizmet hizmet); // Hizmet ekler ve işlem sonucunu döner.
        Task<(bool Basarili, string Mesaj)> HizmetGuncelleAsync(Hizmet hizmet); // Hizmet günceller ve işlem sonucunu döner.
        Task<(bool Basarili, string Mesaj)> HizmetSilAsync(int id); // Hizmet siler ve işlem sonucunu döner.

        // Veteriner Hekim ve Müsaitlik İşlemleri
        Task<List<VeterinerHekim>> TumVeterinerleriGetirAsync(int? klinikId = null); // Tüm veteriner hekimleri getirir, opsiyonel olarak klinikId ile filtrelenebilir.
        Task<VeterinerHekim?> VeterinerGetirAsync(int id); // Belirli bir veteriner hekim getirir.
        Task<(bool Basarili, string Mesaj)> VeterinerOlusturAsync(VeterinerOlusturViewModel model); // Veteriner hekim oluşturur ve işlem sonucunu döner.
        Task<(bool Basarili, string Mesaj)> VeterinerGuncelleAsync(VeterinerDuzenleViewModel model); // Veteriner hekim günceller ve işlem sonucunu döner.
        Task<(bool Basarili, string Mesaj)> VeterinerSilAsync(int id); // Veteriner hekim siler ve işlem sonucunu döner.

        // ==================== KLİNİK DAVET İŞLEMLERİ ====================
        Task<(bool Basarili, string Mesaj, string? Token)> KlinikDavetOlusturAsync(
            int klinikId, string davetEdenUserId, KlinikDavetOlusturViewModel model);
        Task<List<KlinikDavet>> KliniginBekleyenDavetleriniGetirAsync(int klinikId);
        Task<(bool Basarili, string Mesaj)> KlinikDavetIptalEtAsync(int davetId, int klinikId);
        Task<DavetOnayViewModel?> DavetDetayGetirAsync(string token);
        Task<List<KlinikDavet>> KullanicininBekleyenDavetleriniGetirAsync(string email);
        Task<(bool Basarili, string Mesaj)> DavetKabulEtAsync(string token, string userId);
    }
}