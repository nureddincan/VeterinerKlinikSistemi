using Microsoft.AspNetCore.Mvc;
using VeterinerKlinikSistemi.Models.DTOs;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Api
{
    // REST API: view yerine JSON döner
    [ApiController]
    [Route("api/klinikler")]
    public class KliniklerApiController : ControllerBase
    {
        private readonly IApiRaporService _apiRaporService;

        public KliniklerApiController(IApiRaporService apiRaporService)
        {
            _apiRaporService = apiRaporService;
        }

        // GET /api/klinikler?arama=&hizmet=  (herkese açık)
        [HttpGet]
        [ProducesResponseType(typeof(List<KlinikApiDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetKlinikler([FromQuery] string? arama, [FromQuery] string? hizmet)
        {
            var klinikler = await _apiRaporService.KlinikleriFiltreleAsync(arama, hizmet);
            return Ok(klinikler);
        }

        // GET /api/klinikler/{id}, yoksa 404
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(KlinikApiDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetKlinik(int id)
        {
            var klinik = await _apiRaporService.KlinikDetayDtoGetirAsync(id);
            if (klinik == null)
            {   
                // Problem(): standart hata formatı (ProblemDetails)
                return Problem(detail: "Klinik bulunamadı.", statusCode: StatusCodes.Status404NotFound);
            }

            return Ok(klinik);
        }
    }
}