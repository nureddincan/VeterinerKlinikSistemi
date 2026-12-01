using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinikSistemi.Models.DTOs;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Api
{
    [ApiController]
    [Route("api/raporlar")]
    [Authorize(Roles = "Admin,Veteriner")]
    public class RaporlarApiController : ControllerBase
    {
        private readonly IApiRaporService _apiRaporService;

        public RaporlarApiController(IApiRaporService apiRaporService)
        {
            _apiRaporService = apiRaporService;
        }

        // GET: /api/raporlar/klinik-ozet?klinikId=1&baslangic=2026-11-01&bitis=2026-12-31
        [HttpGet("klinik-ozet")]
        [ProducesResponseType(typeof(KlinikRaporApiDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetKlinikOzet(
            [FromQuery] int klinikId,
            [FromQuery] DateOnly? baslangic,
            [FromQuery] DateOnly? bitis)
        {
            var rapor = await _apiRaporService.KlinikRaporuGetirAsync(klinikId, baslangic, bitis);
            if (rapor == null)
            {
                return NotFound(new { mesaj = "Belirtilen klinik bulunamadı." });
            }

            return Ok(rapor);
        }
    }
}