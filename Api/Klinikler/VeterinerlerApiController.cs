using Microsoft.AspNetCore.Mvc;
using VeterinerKlinikSistemi.Models.DTOs;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Api
{
    [ApiController]
    [Route("api/veterinerler")]
    public class VeterinerlerApiController : ControllerBase
    {
        private readonly IApiRaporService _apiRaporService;

        public VeterinerlerApiController(IApiRaporService apiRaporService)
        {
            _apiRaporService = apiRaporService;
        }

        // GET /api/veterinerler : klinik, uzmanlık, hizmet ve güne göre filtre
        [HttpGet]
        [ProducesResponseType(typeof(List<VeterinerApiDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetVeterinerler(
            [FromQuery] int? klinikId,
            [FromQuery] string? uzmanlik,
            [FromQuery] int? hizmetId,
            [FromQuery] DayOfWeek? gun)
        {
            var hekimler = await _apiRaporService.VeterinerleriFiltreleAsync(
                klinikId, uzmanlik, hizmetId, gun);
            return Ok(hekimler);
        }
    }
}