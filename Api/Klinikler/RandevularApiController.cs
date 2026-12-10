using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinikSistemi.Models.DTOs;
using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Models.ViewModels;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Api
{
    // Randevu API'si
    [ApiController]
    [Route("api/randevular")]
    public class RandevularApiController : ControllerBase
    {
        private readonly IRandevuService _randevuService;
        private readonly IApiRaporService _apiRaporService;
        private readonly UserManager<AppUser> _userManager;

        public RandevularApiController(
            IRandevuService randevuService,
            IApiRaporService apiRaporService,
            UserManager<AppUser> userManager)
        {
            _randevuService = randevuService;
            _apiRaporService = apiRaporService;
            _userManager = userManager;
        }

        // GET /api/randevular/uygun-saatler
        [HttpGet("uygun-saatler")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUygunSaatler(
            [FromQuery] int veterinerHekimId,
            [FromQuery] int hizmetId,
            [FromQuery] DateOnly tarih)
        {
            if (veterinerHekimId <= 0 || hizmetId <= 0 || tarih == default)
            {
                return HataYaniti("Geçerli bir veterinerHekimId, hizmetId ve tarih giriniz.", HataTuru.GecersizIstek);
            }

            var sonuc = await _randevuService.UygunSaatleriHesaplaAsync(veterinerHekimId, hizmetId, tarih);
            if (sonuc.Tur != HataTuru.Yok)
            {
                return HataYaniti(sonuc.Mesaj, sonuc.Tur);
            }

            return Ok(new { mesaj = sonuc.Mesaj, saatler = sonuc.Saatler });
        }

        // GET /api/randevular/benim : giriş yapan üyenin randevuları
        [Authorize(Roles = "Uye")]
        [HttpGet("benim")]
        [ProducesResponseType(typeof(List<RandevuApiDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBenimRandevularim([FromQuery] string? durum)
        {
            var sahipId = _userManager.GetUserId(User)!;
            var randevular = await _apiRaporService.KullaniciRandevulariniDtoGetirAsync(sahipId, durum);
            return Ok(randevular);
        }

        // POST /api/randevular : başarılıysa 201
        [Authorize(Roles = "Uye")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> RandevuOlustur([FromBody] RandevuOlusturApiRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Üye Id'si istekten değil oturumdan alınır
            var sahipId = _userManager.GetUserId(User)!;
            var viewModel = new RandevuOlusturViewModel
            {
                EvcilHayvanId = request.EvcilHayvanId,
                KlinikId = request.KlinikId,
                HizmetId = request.HizmetId,
                VeterinerHekimId = request.VeterinerHekimId,
                Tarih = request.Tarih,
                BaslangicSaati = request.BaslangicSaati
            };

            var sonuc = await _randevuService.RandevuOlusturAsync(viewModel, sahipId);
            if (!sonuc.Basarili)
            {
                return HataYaniti(sonuc.Mesaj, sonuc.Tur);
            }

            return StatusCode(StatusCodes.Status201Created, new { mesaj = sonuc.Mesaj });
        }
        // Servisteki hata türü HTTP koduna çevrilir: 404, 409, diğerleri 400
        private ObjectResult HataYaniti(string mesaj, HataTuru tur) => Problem(
            detail: mesaj,
            statusCode: tur switch
            {
                HataTuru.Bulunamadi => StatusCodes.Status404NotFound,
                HataTuru.Cakisma => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status400BadRequest
            });
    }
}