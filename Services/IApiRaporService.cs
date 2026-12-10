using VeterinerKlinikSistemi.Models.DTOs;

namespace VeterinerKlinikSistemi.Services
{
    public interface IApiRaporService
    {
        // API ve MCP için okuma sorguları
        Task<List<KlinikApiDto>> KlinikleriFiltreleAsync(string? arama, string? hizmetAdi);
        Task<KlinikApiDto?> KlinikDetayDtoGetirAsync(int id);
        Task<List<VeterinerApiDto>> VeterinerleriFiltreleAsync(
            int? klinikId, string? uzmanlik, int? hizmetId, DayOfWeek? gun);
        Task<List<RandevuApiDto>> KullaniciRandevulariniDtoGetirAsync(string sahipId, string? durum);
        Task<KlinikRaporApiDto?> KlinikRaporuGetirAsync(int klinikId, DateOnly? baslangic, DateOnly? bitis);
    }
}