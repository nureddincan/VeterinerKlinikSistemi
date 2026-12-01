using Microsoft.AspNetCore.Mvc;
using VeterinerKlinikSistemi.Models.DTOs;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Api
{
    [ApiController] // Bu sınıfın bir API denetleyicisi olduğunu belirtir. Bu, HTTP isteklerini işlemek ve yanıtlar döndürmek için kullanılır.
    [Route("api/klinikler")] // Bu denetleyicinin temel URL yolunu belirtir. Bu, tüm eylem yöntemlerinin "/api/klinikler" yoluyla erişilebileceği anlamına gelir. Endpointler, bu temel yolun altına eklenir.
    public class KliniklerApiController : ControllerBase // ControllerBase sınıfından türetilir, bu da temel HTTP işleme yeteneklerini sağlar. Bu sınıf, API denetleyicileri için temel işlevsellik sunar.
    {
        private readonly IApiRaporService _apiRaporService; // IApiRaporService türünde bir alan. Bu, API rapor hizmetlerini kullanmak için bir bağımlılık olarak enjekte edilir. Bu hizmet, klinik ve veteriner bilgilerini almak ve filtrelemek için kullanılır.

        public KliniklerApiController(IApiRaporService apiRaporService) // KliniklerApiController sınıfının yapıcı metodu. Bu metod, IApiRaporService türünde bir bağımlılığı alır ve _apiRaporService alanına atar. Bu, denetleyicinin API rapor hizmetlerini kullanabilmesini sağlar.
        {
            _apiRaporService = apiRaporService;
        }

        // GET: /api/klinikler?arama=sakarya&hizmet=asi
        [HttpGet] // Bu eylem yöntemi, HTTP GET isteklerini işler. Bu, kullanıcıların kliniklerin listesini almak için bu endpointi kullanabileceği anlamına gelir.
        [ProducesResponseType(typeof(List<KlinikApiDto>), StatusCodes.Status200OK)] // Bu eylem yönteminin başarılı bir yanıt döndürdüğünde, yanıtın türünün List<KlinikApiDto> olduğunu belirtir. Bu, API dokümantasyonu ve istemciler için önemlidir.
        public async Task<IActionResult> GetKlinikler([FromQuery] string? arama, [FromQuery] string? hizmet)
        { // Klinikleri filtreleyerek KlinikApiDto türünde bir liste döndüren asenkron eylem yöntemi. Bu metod, isteğe bağlı olarak arama terimi ve hizmet adı parametrelerini alır ve bu kriterlere göre klinikleri filtreler. FromQuery özniteliği, parametrelerin URL sorgu dizesinden alınacağını belirtir.
            var klinikler = await _apiRaporService.KlinikleriFiltreleAsync(arama, hizmet);
            return Ok(klinikler);
        }

        // GET: /api/klinikler/1 Bu eylem yöntemi, belirli bir klinik için detaylı KlinikApiDto döndüren asenkron eylem yöntemidir. Bu metod, klinik kimliğini URL yolundan alır ve bu kimliğe sahip klinik bilgilerini veritabanından getirir.
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(KlinikApiDto), StatusCodes.Status200OK)] // Bu eylem yönteminin başarılı bir yanıt döndürdüğünde, yanıtın türünün KlinikApiDto olduğunu belirtir. Bu, API dokümantasyonu ve istemciler için önemlidir.
        [ProducesResponseType(StatusCodes.Status404NotFound)] // Bu eylem yönteminin, belirtilen klinik bulunamadığında 404 Not Found yanıtı döndürebileceğini belirtir. Bu, API dokümantasyonu ve istemciler için önemlidir.
        public async Task<IActionResult> GetKlinik(int id)
        { // Belirli bir klinik için detaylı KlinikApiDto döndüren asenkron eylem yöntemi. Bu metod, klinik kimliğini URL yolundan alır ve bu kimliğe sahip klinik bilgilerini veritabanından getirir.
            var klinik = await _apiRaporService.KlinikDetayDtoGetirAsync(id); // KlinikDetayDtoGetirAsync metodunu çağırarak, belirtilen id'ye sahip klinik bilgilerini alır. Bu metod, IApiRaporService arayüzü tarafından sağlanan bir hizmettir ve veritabanından klinik bilgilerini getirir.
            if (klinik == null) // Eğer klinik null ise, yani belirtilen id'ye sahip klinik bulunamadıysa, 404 Not Found yanıtı döndürülür. Bu, istemciye belirtilen klinik bulunamadığını bildirir.
            {   
                // NotFound metodu, HTTP 404 yanıtını döndürür. Bu, istemciye belirtilen kaynağın bulunamadığını bildirir.
                return NotFound(new { mesaj = "Klinik bulunamadı." });
                // Bu yapı, anonim bir nesne oluşturur:
                // mesaj: JSON nesnesindeki özellik/anahtar adı
                // "Klinik bulunamadı.": O anahtarın değeri
            }

            return Ok(klinik); // Eğer klinik bulunursa, 200 OK yanıtı döndürülür ve klinik bilgileri JSON formatında istemciye gönderilir. Bu, istemcinin belirtilen klinik bilgilerini almasını sağlar."
        }
    }
}