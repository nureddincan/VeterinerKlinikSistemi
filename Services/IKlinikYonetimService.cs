using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Models.ViewModels;

namespace VeterinerKlinikSistemi.Services
{
    public interface IKlinikYonetimService
    {
        // Klinik işlemleri
        Task<List<Klinik>> TumKlinikleriGetirAsync();
        Task<Klinik?> KlinikGetirAsync(int id);
        Task<(bool Basarili, string Mesaj)> KlinikEkleAsync(Klinik klinik);
        Task<(bool Basarili, string Mesaj)> KlinikGuncelleAsync(Klinik klinik);
        Task<(bool Basarili, string Mesaj)> KlinikSilAsync(int id);

        // Hizmet işlemleri
        Task<List<Hizmet>> TumHizmetleriGetirAsync(int? klinikId = null);
        Task<Hizmet?> HizmetGetirAsync(int id);
        Task<(bool Basarili, string Mesaj)> HizmetEkleAsync(Hizmet hizmet);
        Task<(bool Basarili, string Mesaj)> HizmetGuncelleAsync(Hizmet hizmet);
        Task<(bool Basarili, string Mesaj)> HizmetSilAsync(int id);

        // Veteriner hekim işlemleri
        Task<List<VeterinerHekim>> TumVeterinerleriGetirAsync(int? klinikId = null);
        Task<VeterinerHekim?> VeterinerGetirAsync(int id);
        Task<(bool Basarili, string Mesaj)> VeterinerOlusturAsync(VeterinerOlusturViewModel model);
        Task<(bool Basarili, string Mesaj)> VeterinerGuncelleAsync(VeterinerDuzenleViewModel model);
        Task<(bool Basarili, string Mesaj)> VeterinerSilAsync(int id);

        // Hekim davet sistemi
        Task<(bool Basarili, string Mesaj, string? Token)> KlinikDavetOlusturAsync(
            int klinikId, string davetEdenUserId, KlinikDavetOlusturViewModel model);
        Task<List<KlinikDavet>> KliniginBekleyenDavetleriniGetirAsync(int klinikId);
        Task<(bool Basarili, string Mesaj)> KlinikDavetIptalEtAsync(int davetId, int klinikId);
        Task<DavetOnayViewModel?> DavetDetayGetirAsync(string token);
        Task<List<KlinikDavet>> KullanicininBekleyenDavetleriniGetirAsync(string email);
        Task<(bool Basarili, string Mesaj)> DavetKabulEtAsync(string token, string userId);
    }
}