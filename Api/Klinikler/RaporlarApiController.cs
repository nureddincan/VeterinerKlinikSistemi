using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinikSistemi.Models.DTOs;
using VeterinerKlinikSistemi.Services;
using Microsoft.AspNetCore.Identity;
using VeterinerKlinikSistemi.Models.Entities;

namespace VeterinerKlinikSistemi.Api
{
    [ApiController] // API denetleyici sınıfı
    [Route("api/raporlar")] // API rotası: /api/raporlar
    [Authorize(Roles = "Admin,Veteriner")] // Sadece Admin ve Veteriner rollerine sahip kullanıcılar erişebilir
    public class RaporlarApiController : ControllerBase
    {
        private readonly IApiRaporService _apiRaporService;
        private readonly IRandevuService _randevuService;
        private readonly UserManager<AppUser> _userManager;
        public RaporlarApiController(
    IApiRaporService apiRaporService,
    IRandevuService randevuService,
    UserManager<AppUser> userManager)
        {
            _apiRaporService = apiRaporService;
            _randevuService = randevuService;
            _userManager = userManager;
        }



        // GET: /api/raporlar/klinik-ozet?klinikId=1&baslangic=2026-11-01&bitis=2026-12-31
        [HttpGet("klinik-ozet")]
        [ProducesResponseType(typeof(KlinikRaporApiDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)] // Belirtilen klinik bulunamazsa 404 Not Found döner
        [ProducesResponseType(StatusCodes.Status403Forbidden)] // Veteriner hekim, çalışmadığı klinik için rapor talep ederse 403 Forbidden döner

        public async Task<IActionResult> GetKlinikOzet(
            [FromQuery] int klinikId,
            [FromQuery] DateOnly? baslangic,
            [FromQuery] DateOnly? bitis)
        {
            // Admin tüm klinikleri, veteriner hekim yalnızca çalıştığı kliniği görebilir
            if (!User.IsInRole("Admin"))
            {
                var bilgi = await _randevuService.KlinikSahibiBilgisiGetirAsync(_userManager.GetUserId(User)!);
                if (bilgi.Klinik == null || bilgi.Klinik.Id != klinikId)
                {
                    return Forbid();
                }
            }

            var rapor = await _apiRaporService.KlinikRaporuGetirAsync(klinikId, baslangic, bitis);
            if (rapor == null)
            {
                return Problem(detail: "Belirtilen klinik bulunamadı.", statusCode: StatusCodes.Status404NotFound);
            }

            return Ok(rapor);
        }
    }
}