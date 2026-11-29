using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Models.ViewModels;

namespace VeterinerKlinikSistemi.Services
{
    public interface IKlinikYonetimService
    {
        // Klinik İşlemleri
        Task<List<Klinik>> TumKlinikleriGetirAsync(); // Tüm klinikleri getirir
        Task<Klinik?> KlinikGetirAsync(int id); // Belirli bir klinik getirir. Neden Task?: Asenkron işlemler için Task kullanılır, böylece UI thread'i bloklanmaz ve performans artar.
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
    }
}