using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Models.ViewModels;

namespace VeterinerKlinikSistemi.Services
{
    public interface IRandevuService
    {
        // Dinamik Seçim Yardımcıları (MVC AJAX ve REST API ortak kullanır)
        Task<List<Hizmet>> KliniginHizmetleriniGetirAsync(int klinikId); // Belirli bir klinikte sunulan hizmetleri getirir. Bu, kullanıcıların klinik seçtikten sonra hangi hizmetlerin mevcut olduğunu görmelerini sağlar.
        Task<List<VeterinerHekim>> HizmetiVerenHekimleriGetirAsync(int klinikId, int hizmetId); // Belirli bir klinikte belirli bir hizmeti sunan veteriner hekimleri getirir. Bu, kullanıcıların seçilen hizmet için uygun hekimleri görmelerini sağlar.
        Task<(bool Basarili, string Mesaj, List<UygunSaatSlotDto> Saatler)> UygunSaatleriHesaplaAsync(int veterinerHekimId, int hizmetId, DateOnly tarih, int? haricRandevuId = null); // Belirli bir veteriner hekim ve hizmet için belirli bir tarihte uygun saatleri hesaplar. Bu, kullanıcıların randevu almak istedikleri tarih ve hizmet için uygun saatleri görmelerini sağlar.
    
        // Üye Randevu İşlemleri
        Task<List<Randevu>> UyeninRandevulariniGetirAsync(string sahipId);
        Task<(bool Basarili, string Mesaj)> RandevuOlusturAsync(RandevuOlusturViewModel model, string sahipId);
        Task<(bool Basarili, string Mesaj)> UyeRandevuIptalEtAsync(int randevuId, string sahipId);
        Task<(RandevuDuzenleViewModel? Model, string Mesaj)> UyeRandevuDuzenleModeliGetirAsync(int randevuId, string sahipId);
        Task<(bool Basarili, string Mesaj)> UyeRandevuGuncelleAsync(RandevuDuzenleViewModel model, string sahipId);

        // Veteriner Hekim Paneli İşlemleri (IDOR Korumalı)
        Task<List<VeterinerRandevuListeItemViewModel>> HekiminRandevulariniGetirAsync(string appUserId, RandevuDurumu? durumFiltresi = null);
        Task<VeterinerRandevuDetayViewModel?> HekimRandevuDetayGetirAsync(int randevuId, string appUserId);
        Task<(bool Basarili, string Mesaj)> RandevuDurumGuncelleAsync(int randevuId, string appUserId, RandevuDurumu yeniDurum);
        Task<(bool Basarili, string Mesaj)> MuayeneTamamlaAsync(int randevuId, string appUserId, string? muayeneNotu);
        Task<(bool Basarili, string Mesaj)> HekimRandevudanAsiEkleAsync(int randevuId, string appUserId, AsiKaydiEkleViewModel asiModel);
        Task<AsiKaydiDuzenleViewModel?> HekimAsiDuzenleModeliGetirAsync(int randevuId, int asiId, string appUserId);
        Task<(bool Basarili, string Mesaj)> HekimRandevudanAsiGuncelleAsync(AsiKaydiDuzenleViewModel asiModel, string appUserId);
        Task<(bool KlinikSahibiMi, VeterinerHekim? Hekim, Klinik? Klinik)> KlinikSahibiBilgisiGetirAsync(string appUserId); // Belirli bir kullanıcı için klinik sahibi bilgilerini getirir. Bu, kullanıcıların kendi kliniklerini yönetip yönetemeyeceklerini belirlemelerine yardımcı olur.
    }
}