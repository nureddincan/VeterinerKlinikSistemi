using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Models.ViewModels;

namespace VeterinerKlinikSistemi.Services
{
    public interface IRandevuService
    {
        // Dinamik Seçim Yardımcıları (MVC AJAX ve REST API ortak kullanır)
        Task<List<Hizmet>> KliniginHizmetleriniGetirAsync(int klinikId);
        Task<List<VeterinerHekim>> HizmetiVerenHekimleriGetirAsync(int klinikId, int hizmetId);
        Task<(bool Basarili, string Mesaj, List<UygunSaatSlotDto> Saatler)> UygunSaatleriHesaplaAsync(
            int veterinerHekimId, int hizmetId, DateOnly tarih);

        // Üye Randevu İşlemleri
        Task<List<Randevu>> UyeninRandevulariniGetirAsync(string sahipId);
        Task<(bool Basarili, string Mesaj)> RandevuOlusturAsync(RandevuOlusturViewModel model, string sahipId);
        Task<(bool Basarili, string Mesaj)> UyeRandevuIptalEtAsync(int randevuId, string sahipId);

        // Veteriner Hekim Paneli İşlemleri (IDOR Korumalı)
        Task<List<VeterinerRandevuListeItemViewModel>> HekiminRandevulariniGetirAsync(
            string appUserId, RandevuDurumu? durumFiltresi = null);
        Task<VeterinerRandevuDetayViewModel?> HekimRandevuDetayGetirAsync(int randevuId, string appUserId);
        Task<(bool Basarili, string Mesaj)> RandevuDurumGuncelleAsync(
            int randevuId, string appUserId, RandevuDurumu yeniDurum);
        Task<(bool Basarili, string Mesaj)> MuayeneTamamlaAsync(
            int randevuId, string appUserId, string? muayeneNotu);
        Task<(bool Basarili, string Mesaj)> HekimRandevudanAsiEkleAsync(
            int randevuId, string appUserId, AsiKaydiEkleViewModel asiModel);
    }
}