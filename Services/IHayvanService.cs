using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Models.ViewModels;

namespace VeterinerKlinikSistemi.Services
{
    public interface IHayvanService
    {
        // Üyenin hayvanları (sahipId ile başkasınınki dönmez)
        Task<List<EvcilHayvan>> KullanicininHayvanlariniGetirAsync(string sahipId);
        Task<EvcilHayvan?> HayvanDetayGetirAsync(int hayvanId, string sahipId);
        Task<(bool Basarili, string Mesaj)> HayvanEkleAsync(EvcilHayvanFormViewModel model, string sahipId);
        Task<(bool Basarili, string Mesaj)> HayvanGuncelleAsync(EvcilHayvanFormViewModel model, string sahipId);
        Task<(bool Basarili, string Mesaj)> HayvanSilAsync(int hayvanId, string sahipId);

        // Aşı kayıtları
        Task<(bool Basarili, string Mesaj)> AsiKaydiEkleAsync(GecmisAsiBeyaniViewModel model, string sahipId);
        Task<(bool Basarili, string Mesaj)> VeterinerAsiKaydiEkleAsync(AsiKaydiEkleViewModel model);
        Task<(bool Basarili, string Mesaj)> AsiKaydiSilAsync(int asiId, string sahipId);
        Task<AsiBeyaniDuzenleViewModel?> AsiBeyaniDuzenleModeliGetirAsync(int asiId, string sahipId);
        Task<(bool Basarili, string Mesaj)> AsiBeyaniGuncelleAsync(AsiBeyaniDuzenleViewModel model, string sahipId);
        Task<(bool Basarili, string Mesaj)> VeterinerAsiKaydiGuncelleAsync(AsiKaydiDuzenleViewModel model);
    }
}