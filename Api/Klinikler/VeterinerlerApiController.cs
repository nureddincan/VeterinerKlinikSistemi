using Microsoft.AspNetCore.Mvc;
using VeterinerKlinikSistemi.Models.DTOs;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Api
{
    [ApiController] // Bu sınıfın bir API denetleyicisi olduğunu belirtir. Bu, HTTP isteklerini işlemek ve yanıtlar döndürmek için kullanılır.
    [Route("api/veterinerler")] // Bu denetleyicinin temel URL yolunu belirtir. Bu, tüm eylem yöntemlerinin "/api/veterinerler" yoluyla erişilebileceği anlamına gelir. Endpointler, bu temel yolun altına eklenir.
    public class VeterinerlerApiController : ControllerBase // ControllerBase sınıfından türetilir, bu da temel HTTP işleme yeteneklerini sağlar. Bu sınıf, API denetleyicileri için temel işlevsellik sunar.
    {
        private readonly IApiRaporService _apiRaporService; // IApiRaporService türünde bir alan. Bu, API rapor hizmetlerini kullanmak için bir bağımlılık olarak enjekte edilir. Bu hizmet, klinik ve veteriner bilgilerini almak ve filtrelemek için kullanılır.

        public VeterinerlerApiController(IApiRaporService apiRaporService) // VeterinerlerApiController sınıfının yapıcı metodu. Bu metod, IApiRaporService türünde bir bağımlılığı alır ve _apiRaporService alanına atar. Bu, denetleyicinin API rapor hizmetlerini kullanabilmesini sağlar.
        {
            _apiRaporService = apiRaporService;
        }

        // GET: /api/veterinerler?klinikId=1&uzmanlik=cerrahi&hizmetId=2&gun=Monday
        [HttpGet] // Bu eylem yöntemi, HTTP GET isteklerini işler. Bu, kullanıcıların veterinerlerin listesini almak için bu endpointi kullanabileceği anlamına gelir.
        [ProducesResponseType(typeof(List<VeterinerApiDto>), StatusCodes.Status200OK)] // Bu eylem yönteminin başarılı bir yanıt döndürdüğünde, yanıtın türünün List<VeterinerApiDto> olduğunu belirtir. Bu, API dokümantasyonu ve istemciler için önemlidir.
        public async Task<IActionResult> GetVeterinerler( // Veteriner hekimleri filtreleyerek VeterinerApiDto türünde bir liste döndüren asenkron eylem yöntemi. Bu metod, isteğe bağlı olarak klinik kimliği, uzmanlık alanı, hizmet kimliği ve çalışma günü parametrelerini alır ve bu kriterlere göre veteriner hekimleri filtreler. FromQuery özniteliği, parametrelerin URL sorgu dizesinden alınacağını belirtir.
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