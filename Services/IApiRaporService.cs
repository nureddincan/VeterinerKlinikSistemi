using VeterinerKlinikSistemi.Models.DTOs;

namespace VeterinerKlinikSistemi.Services
{
    public interface IApiRaporService // Veteriner Klinik Sistemi için API rapor hizmetlerini tanımlayan arayüz
    {
        Task<List<KlinikApiDto>> KlinikleriFiltreleAsync(string? arama, string? hizmetAdi);  // Klinikleri filtreleyerek DTO listesi döndürür
        Task<KlinikApiDto?> KlinikDetayDtoGetirAsync(int id); // Belirli bir klinik için detaylı DTO döndürür
        Task<List<VeterinerApiDto>> VeterinerleriFiltreleAsync( // Veteriner hekimleri filtreleyerek DTO listesi döndürür
            int? klinikId, string? uzmanlik, int? hizmetId, DayOfWeek? gun);
        Task<List<RandevuApiDto>> KullaniciRandevulariniDtoGetirAsync(string sahipId, string? durum); // Kullanıcının randevularını filtreleyerek DTO listesi döndürür
        Task<KlinikRaporApiDto?> KlinikRaporuGetirAsync(int klinikId, DateOnly? baslangic, DateOnly? bitis); // Belirli bir klinik için rapor DTO'su döndürür
    }
}