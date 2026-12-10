using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinikSistemi.Models.DTOs;
using VeterinerKlinikSistemi.Services;
using Microsoft.AspNetCore.Identity;
using VeterinerKlinikSistemi.Models.Entities;

namespace VeterinerKlinikSistemi.Api
{
    // Rapor API'si, yalnızca Admin ve Veteriner
    [ApiController]
    [Route("api/raporlar")]
    [Authorize(Roles = "Admin,Veteriner")]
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



        // GET /api/raporlar/klinik-ozet?klinikId=1
        [HttpGet("klinik-ozet")]
        [ProducesResponseType(typeof(KlinikRaporApiDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

        public async Task<IActionResult> GetKlinikOzet(
            [FromQuery] int klinikId,
            [FromQuery] DateOnly? baslangic,
            [FromQuery] DateOnly? bitis)
        {
            // Veteriner yalnızca kendi kliniğinin raporunu görebilir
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