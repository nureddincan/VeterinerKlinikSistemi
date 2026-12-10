using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinikSistemi.Models.DTOs;
using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Models.ViewModels;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Api
{
    [ApiController]
    [Route("api/randevular")]
    public class RandevularApiController : ControllerBase
    {
        private readonly IRandevuService _randevuService; // IRandevuService türünde bir alan. Bu, randevu hizmetlerini kullanmak için bir bağımlılık olarak enjekte edilir. Bu hizmet, randevuların oluşturulması ve uygun saatlerin hesaplanması gibi işlemleri gerçekleştirmek için kullanılır.
        private readonly IApiRaporService _apiRaporService; // IApiRaporService türünde bir alan. Bu, API rapor hizmetlerini kullanmak için bir bağımlılık olarak enjekte edilir. Bu hizmet, kullanıcıların randevularını filtreleyerek DTO listesi döndürmek için kullanılır.
        private readonly UserManager<AppUser> _userManager; // UserManager<AppUser> türünde bir alan. Bu, kullanıcı yönetimi işlemlerini gerçekleştirmek için kullanılır. Kullanıcı kimliğini almak ve kullanıcıya ait randevuları filtrelemek için kullanılır.

        public RandevularApiController(
            IRandevuService randevuService,
            IApiRaporService apiRaporService,
            UserManager<AppUser> userManager) // RandevularApiController sınıfının yapıcı metodu. Bu metod, IRandevuService, IApiRaporService ve UserManager<AppUser> türlerinde bağımlılıkları alır ve ilgili alanlara atar. Bu, denetleyicinin randevu hizmetlerini, API rapor hizmetlerini ve kullanıcı yönetimi işlemlerini kullanabilmesini sağlar.
        {
            _randevuService = randevuService;
            _apiRaporService = apiRaporService;
            _userManager = userManager;
        }

        // GET: /api/randevular/uygun-saatler?veterinerHekimId=1&hizmetId=1&tarih=2026-12-05
        [HttpGet("uygun-saatler")] // Bu eylem yöntemi, belirli bir veteriner hekim ve hizmet için uygun saatleri hesaplar ve döndürür. Bu metod, veteriner hekim kimliği, hizmet kimliği ve tarih parametrelerini alır ve bu kriterlere göre uygun saatleri hesaplar.
        [ProducesResponseType(StatusCodes.Status200OK)] // Bu eylem yönteminin başarılı bir yanıt döndürdüğünde, yanıtın türünün 200 OK olduğunu belirtir. Bu, API dokümantasyonu ve istemciler için önemlidir.
        [ProducesResponseType(StatusCodes.Status400BadRequest)] // Geçersiz parametreler verildiğinde 400 Bad Request yanıtı döner
        [ProducesResponseType(StatusCodes.Status404NotFound)] // Belirtilen veteriner hekim veya hizmet bulunamazsa 404 Not Found döner
        public async Task<IActionResult> GetUygunSaatler(
            [FromQuery] int veterinerHekimId,
            [FromQuery] int hizmetId,
            [FromQuery] DateOnly tarih)
        { // Belirli bir veteriner hekim ve hizmet için uygun saatleri hesaplayan asenkron eylem yöntemi. Bu metod, veteriner hekim kimliği, hizmet kimliği ve tarih parametrelerini alır ve bu kriterlere göre uygun saatleri hesaplar. FromQuery özniteliği, parametrelerin URL sorgu dizesinden alınacağını belirtir.
            // tarih yazılmazsa 0001-01-01 gelir, bu da geçersiz istektir
            if (veterinerHekimId <= 0 || hizmetId <= 0 || tarih == default)
            {
                return HataYaniti("Geçerli bir veterinerHekimId, hizmetId ve tarih giriniz.", HataTuru.GecersizIstek);
            }

            var sonuc = await _randevuService.UygunSaatleriHesaplaAsync(veterinerHekimId, hizmetId, tarih);
            if (sonuc.Tur != HataTuru.Yok)
            {
                return HataYaniti(sonuc.Mesaj, sonuc.Tur);
            }

            // Boş saat kalmaması hata değildir, 200 OK döner
            return Ok(new { mesaj = sonuc.Mesaj, saatler = sonuc.Saatler });
        }

        // GET: /api/randevular/benim?durum=Onaylandi
        [Authorize(Roles = "Uye")] // Bu eylem yöntemi, yalnızca "Uye" rolüne sahip kullanıcılar tarafından erişilebilir. Bu, kullanıcıların kendi randevularını görüntüleyebilmesi için yetkilendirme sağlar.  
        [HttpGet("benim")] // Bu eylem yöntemi, kullanıcının kendi randevularını filtreleyerek RandevuApiDto türünde bir liste döndürür. Bu metod, isteğe bağlı olarak durum parametresini alır ve bu kriterlere göre kullanıcının randevularını filtreler. FromQuery özniteliği, parametrenin URL sorgu dizesinden alınacağını belirtir.
        [ProducesResponseType(typeof(List<RandevuApiDto>), StatusCodes.Status200OK)] // Bu eylem yönteminin başarılı bir yanıt döndürdüğünde, yanıtın türünün List<RandevuApiDto> olduğunu belirtir. Bu, API dokümantasyonu ve istemciler için önemlidir.
        public async Task<IActionResult> GetBenimRandevularim([FromQuery] string? durum)
        { // Kullanıcının kendi randevularını filtreleyerek RandevuApiDto türünde bir liste döndüren asenkron eylem yöntemi. Bu metod, isteğe bağlı olarak durum parametresini alır ve bu kriterlere göre kullanıcının randevularını filtreler. FromQuery özniteliği, parametrenin URL sorgu dizesinden alınacağını belirtir.
            var sahipId = _userManager.GetUserId(User)!;
            var randevular = await _apiRaporService.KullaniciRandevulariniDtoGetirAsync(sahipId, durum);
            return Ok(randevular);
        }

        // POST: /api/randevular
        [Authorize(Roles = "Uye")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)] // Seçilen saat doluysa 409 Conflict döner
        public async Task<IActionResult> RandevuOlustur([FromBody] RandevuOlusturApiRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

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
        // Servisten gelen hata türünü HTTP durum koduna çevirip ProblemDetails yanıtı üretir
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