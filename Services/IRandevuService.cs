using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Models.ViewModels;

namespace VeterinerKlinikSistemi.Services
{
    public interface IRandevuService
    {
        // Randevu formu ve uygun saatler
        Task<List<Hizmet>> KliniginHizmetleriniGetirAsync(int klinikId);
        Task<List<VeterinerHekim>> HizmetiVerenHekimleriGetirAsync(int klinikId, int hizmetId);
        Task<UygunSaatSonucu> UygunSaatleriHesaplaAsync(int veterinerHekimId, int hizmetId, DateOnly tarih, int? haricRandevuId = null);
    
        // Üyenin randevu işlemleri
        Task<List<Randevu>> UyeninRandevulariniGetirAsync(string sahipId);
        Task<IslemSonucu> RandevuOlusturAsync(RandevuOlusturViewModel model, string sahipId);
        Task<(bool Basarili, string Mesaj)> UyeRandevuIptalEtAsync(int randevuId, string sahipId);
        Task<(RandevuDuzenleViewModel? Model, string Mesaj)> UyeRandevuDuzenleModeliGetirAsync(int randevuId, string sahipId);
        Task<(bool Basarili, string Mesaj)> UyeRandevuGuncelleAsync(RandevuDuzenleViewModel model, string sahipId);

        // Hekimin randevu ve muayene işlemleri
        Task<List<VeterinerRandevuListeItemViewModel>> HekiminRandevulariniGetirAsync(string appUserId, RandevuDurumu? durumFiltresi = null);
        Task<VeterinerRandevuDetayViewModel?> HekimRandevuDetayGetirAsync(int randevuId, string appUserId);
        Task<(bool Basarili, string Mesaj)> RandevuDurumGuncelleAsync(int randevuId, string appUserId, RandevuDurumu yeniDurum);
        Task<(bool Basarili, string Mesaj)> MuayeneTamamlaAsync(int randevuId, string appUserId, string? muayeneNotu);
        Task<(bool Basarili, string Mesaj)> HekimRandevudanAsiEkleAsync(int randevuId, string appUserId, AsiKaydiEkleViewModel asiModel);
        Task<AsiKaydiDuzenleViewModel?> HekimAsiDuzenleModeliGetirAsync(int randevuId, int asiId, string appUserId);
        Task<(bool Basarili, string Mesaj)> HekimRandevudanAsiGuncelleAsync(AsiKaydiDuzenleViewModel asiModel, string appUserId);
        // Giriş yapan hekim klinik sahibi mi
        Task<(bool KlinikSahibiMi, VeterinerHekim? Hekim, Klinik? Klinik)> KlinikSahibiBilgisiGetirAsync(string appUserId);
    }
}