using System.ComponentModel; // System.ComponentModel ad alanı, Windows Forms ve WPF uygulamalarında kullanılan bileşenlerin özelliklerini ve davranışlarını tanımlamak için kullanılır. Bu alan, özellikle veri bağlama, özelliklerin görüntülenmesi ve düzenlenmesi gibi konularda kullanılır.
using System.Text.Json; // System.Text.Json ad alanı, JSON verilerini işlemek için kullanılan sınıfları içerir. Bu alan, JSON verilerini serileştirme (serialize) ve serileştirilmiş JSON verilerini nesnelere dönüştürme (deserialize) işlemlerini gerçekleştirmek için kullanılır. JsonSerializer sınıfı, bu işlemleri kolaylaştırmak için çeşitli yöntemler sunar.
using Microsoft.AspNetCore.Identity; // Microsoft.AspNetCore.Identity ad alanı, ASP.NET Core uygulamalarında kimlik doğrulama ve yetkilendirme işlemlerini yönetmek için kullanılan sınıfları içerir. Bu alan, kullanıcı yönetimi, rol yönetimi, şifre politikaları ve kimlik doğrulama süreçlerini kolaylaştırmak için çeşitli sınıflar ve arabirimler sağlar.
using ModelContextProtocol.Server; // ModelContextProtocol.Server ad alanı, Model Context Protocol (MCP) sunucu tarafı işlevselliğini sağlayan sınıfları içerir. MCP, istemci ve sunucu arasında veri alışverişini ve araçların yönetimini kolaylaştırmak için kullanılan bir protokoldür. Bu alan, MCP sunucusunun yapılandırılması, araçların eklenmesi ve istemci isteklerinin işlenmesi gibi işlemleri yönetmek için gerekli sınıfları sağlar.
using VeterinerKlinikSistemi.Models.Entities; // VeterinerKlinikSistemi.Models.Entities ad alanı, veteriner klinik sistemi uygulamasında kullanılan veri modellerini ve varlık sınıflarını içerir. Bu alan, uygulamanın veritabanı ile etkileşimde bulunmasını sağlayan sınıfları ve ilişkili özellikleri tanımlar. Örneğin, kullanıcılar, randevular, hayvanlar ve klinikler gibi temel varlıklar bu alanda tanımlanır.
using VeterinerKlinikSistemi.Models.ViewModels; // VeterinerKlinikSistemi.Models.ViewModels ad alanı, veteriner klinik sistemi uygulamasında kullanılan ViewModel sınıflarını içerir. ViewModel'ler, kullanıcı arayüzü ile veri modelleri arasında veri aktarımını kolaylaştırmak için kullanılır. Bu alan, kullanıcıdan alınan verileri işlemek, doğrulamak ve uygun formatta sunmak için gerekli sınıfları sağlar.
using VeterinerKlinikSistemi.Services; // VeterinerKlinikSistemi.Services ad alanı, veteriner klinik sistemi uygulamasında kullanılan servis sınıflarını içerir. Bu alan, uygulamanın iş mantığını ve veri işleme süreçlerini yönetmek için gerekli hizmetleri sağlar. Örneğin, randevu yönetimi, hayvan yönetimi ve raporlama gibi işlemler bu alandaki servisler aracılığıyla gerçekleştirilir.

namespace VeterinerKlinikSistemi.Mcp
{
    [McpServerToolType] // MCP sunucusuna ait bir araç türünü belirtir. Bu attribute, MCP sunucusunun bu sınıfın bir araç olduğunu anlamasını sağlar ve ilgili yapılandırmaları yapmasına olanak tanır.
    public class VeterinerKlinikMcpTools
    {
        private readonly IRandevuService _randevuService; // IRandevuService, randevu yönetimi ile ilgili işlemleri gerçekleştiren bir servis arabirimidir. Bu servis, randevuların oluşturulması, güncellenmesi, silinmesi ve uygun saatlerin hesaplanması gibi işlevleri sağlar. MCP araçları bu servis aracılığıyla randevu işlemlerini gerçekleştirebilir.
        private readonly IHayvanService _hayvanService; // IHayvanService, hayvan yönetimi ile ilgili işlemleri gerçekleştiren bir servis arabirimidir. Bu servis, kullanıcıların sahip olduğu evcil hayvanların bilgilerini yönetmek, aşı kayıtlarını takip etmek ve hayvanlarla ilgili diğer işlemleri gerçekleştirmek için kullanılır. MCP araçları bu servis aracılığıyla hayvan verilerine erişebilir ve yönetebilir.
        private readonly IApiRaporService _apiRaporService; // IApiRaporService, API raporlama ve veri çekme işlemlerini gerçekleştiren bir servis arabirimidir. Bu servis, sistemdeki kliniklerin, randevuların ve kullanıcıların verilerini raporlamak, filtrelemek ve DTO (Data Transfer Object) formatında sunmak için kullanılır. MCP araçları bu servis aracılığıyla sistem verilerini raporlayabilir ve analiz edebilir.
        private readonly IHttpContextAccessor _httpContextAccessor; // IHttpContextAccessor, HTTP bağlamına (HttpContext) erişim sağlayan bir servis arabirimidir. Bu servis, uygulamanın herhangi bir yerinde mevcut HTTP isteği ve yanıt bilgilerine erişim sağlar. Örneğin, kullanıcı kimlik doğrulama bilgilerini veya istek başlıklarını almak için kullanılabilir. MCP araçları bu servis aracılığıyla kullanıcı oturum bilgilerine ve HTTP başlıklarına erişebilir.
        private readonly UserManager<AppUser> _userManager; // UserManager<AppUser>, ASP.NET Core Identity framework'ü tarafından sağlanan bir kullanıcı yönetim sınıfıdır. Bu sınıf, kullanıcıların oluşturulması, güncellenmesi, silinmesi, şifre yönetimi ve rol atamaları gibi işlemleri gerçekleştirmek için kullanılır. MCP araçları bu sınıf aracılığıyla kullanıcı hesaplarını yönetebilir ve doğrulama işlemlerini gerçekleştirebilir.
        private readonly IConfiguration _configuration; // IConfiguration, uygulamanın yapılandırma ayarlarına erişim sağlayan bir arabirimdir. Bu arabirim, uygulamanın appsettings.json dosyası, çevresel değişkenler veya diğer yapılandırma kaynaklarından gelen ayarları okumak ve kullanmak için kullanılır. MCP araçları bu arabirim aracılığıyla uygulama yapılandırmalarına erişebilir ve gerekli ayarları alabilir.

        private static readonly JsonSerializerOptions JsonAyarlari = new() // JsonSerializerOptions, JSON serileştirme ve serileştirilmiş JSON verilerini nesnelere dönüştürme işlemlerini yapılandırmak için kullanılan bir sınıftır. Bu örnekte, JsonAyarlari adında bir JsonSerializerOptions nesnesi oluşturulmuş ve WriteIndented özelliği true olarak ayarlanmıştır. Bu, JSON çıktısının daha okunabilir olması için girintili (indented) formatta yazılmasını sağlar. MCP araçları bu ayarları kullanarak JSON verilerini serileştirebilir ve daha anlaşılır bir şekilde sunabilir.
        {
            WriteIndented = true
        };

        public VeterinerKlinikMcpTools(
            IRandevuService randevuService,
            IHayvanService hayvanService,
            IApiRaporService apiRaporService,
            IHttpContextAccessor httpContextAccessor,
            UserManager<AppUser> userManager,
            IConfiguration configuration) // VeterinerKlinikMcpTools sınıfının yapıcı (constructor) metodudur. Bu metod, sınıfın ihtiyaç duyduğu servisleri ve bağımlılıkları alır ve sınıfın özel alanlarına atar. Bu sayede MCP araçları, randevu yönetimi, hayvan yönetimi, raporlama, HTTP bağlamı erişimi, kullanıcı yönetimi ve yapılandırma ayarlarına erişebilir ve gerekli işlemleri gerçekleştirebilir.
        {
            _randevuService = randevuService;
            _hayvanService = hayvanService;
            _apiRaporService = apiRaporService;
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
            _configuration = configuration;
        }

        // ==================== YETKİLENDİRME YARDIMCISI ====================

        private async Task<(AppUser? Kullanici, string? Hata)> YetkiliUyeGetirAsync() // YetkiliUyeGetirAsync metodu, MCP araçlarını kullanan kullanıcının yetkili bir "Uye" (Hayvan Sahibi) olup olmadığını kontrol eder ve kullanıcı bilgilerini döndürür. Bu metod, hem tarayıcı oturumu (cookie) hem de harici MCP istemcisi (MCP Inspector) başlık kontrollerini yapar. Eğer kullanıcı doğrulanamazsa veya yetkili değilse, uygun hata mesajını döndürür.
        {
            var httpContext = _httpContextAccessor.HttpContext; // IHttpContextAccessor aracılığıyla mevcut HTTP bağlamına (HttpContext) erişir. Bu, MCP araçlarının çalıştığı ortamda kullanıcı oturum bilgilerini ve HTTP istek başlıklarını almak için kullanılır.
            if (httpContext == null) // Eğer HTTP bağlamı bulunamazsa, MCP aracının çalıştığı ortamda bir sorun olduğunu gösterir ve kullanıcı doğrulaması yapılamaz. Bu durumda, null değer ve hata mesajı döndürülür.
            {
                return (null, "HTTP bağlamı bulunamadı.");
            }

            AppUser? kullanici = null; // AppUser sınıfı, uygulamanın kullanıcılarını temsil eden bir varlık sınıfıdır. Bu değişken, doğrulanan kullanıcıyı tutmak için kullanılır. Başlangıçta null olarak atanır ve kullanıcı doğrulandıktan sonra gerçek kullanıcı nesnesi ile doldurulur.

            // 1. Tarayıcı oturumu (Cookie) varsa doğrudan kullanıcıyı al
            if (httpContext.User?.Identity?.IsAuthenticated == true) // httpContext.User.Identity.IsAuthenticated özelliği, mevcut HTTP isteğinin kimlik doğrulamasının başarılı olup olmadığını kontrol eder. Eğer kullanıcı tarayıcı oturumu (cookie) ile doğrulanmışsa, bu özellik true döner ve MCP aracı doğrudan kullanıcı bilgilerini alabilir. Bu durumda, kullanıcıyı almak için UserManager sınıfının GetUserAsync metodu çağrılır.
            {
                kullanici = await _userManager.GetUserAsync(httpContext.User);
            }
            else // Eğer tarayıcı oturumu (cookie) yoksa, MCP aracının başlık kontrolleri ile kullanıcı doğrulaması yapılır. Bu durumda, MCP istemcisinden gelen X-Mcp-Api-Key ve X-Kullanici-Email başlıkları kontrol edilir. Eğer başlıklar geçerli değilse veya eksikse, uygun hata mesajı döndürülür. Başlıklar geçerliyse, UserManager sınıfının FindByEmailAsync metodu ile kullanıcı bilgileri alınır.
            {
                // 2. Harici MCP istemcisi (MCP Inspector) başlık kontrolü
                var beklenenAnahtar = _configuration["Mcp:ApiKey"]; // MCP istemcisinden gelen X-Mcp-Api-Key başlığı ile karşılaştırılacak beklenen anahtar, uygulamanın yapılandırma ayarlarından (appsettings.json veya çevresel değişkenler) alınır. Bu anahtar, MCP istemcilerinin sunucuya yetkili bir şekilde bağlanmasını sağlamak için kullanılır. Eğer yapılandırmada bu anahtar bulunamazsa, MCP aracının çalışması engellenir ve uygun hata mesajı döndürülür.
                var gelenAnahtar = httpContext.Request.Headers["X-Mcp-Api-Key"].ToString(); // MCP istemcisinden gelen X-Mcp-Api-Key başlığı, MCP sunucusuna yapılan isteğin yetkili olup olmadığını kontrol etmek için kullanılır. Bu başlık, MCP istemcisi tarafından gönderilir ve sunucu tarafında beklenen anahtar ile karşılaştırılır. Eğer başlık eksik veya geçersizse, kullanıcı doğrulaması yapılamaz ve uygun hata mesajı döndürülür.
                var gelenEmail = httpContext.Request.Headers["X-Kullanici-Email"].ToString(); // MCP istemcisinden gelen X-Kullanici-Email başlığı, MCP sunucusuna yapılan isteğin hangi kullanıcıya ait olduğunu belirlemek için kullanılır. Bu başlık, MCP istemcisi tarafından gönderilir ve sunucu tarafında kullanıcı bilgilerini almak için kullanılır. Eğer başlık eksikse veya geçersizse, kullanıcı doğrulaması yapılamaz ve uygun hata mesajı döndürülür.

                if (string.IsNullOrWhiteSpace(beklenenAnahtar) || gelenAnahtar != beklenenAnahtar)
                {
                    return (null, "Yetkisiz erişim (401): Geçerli oturum veya X-Mcp-Api-Key başlığı gereklidir.");
                }

                if (string.IsNullOrWhiteSpace(gelenEmail))
                {
                    return (null, "Yetkisiz erişim (401): X-Kullanici-Email başlığı eksik.");
                }

                kullanici = await _userManager.FindByEmailAsync(gelenEmail.Trim()); // MCP istemcisinden gelen e-posta adresi ile kullanıcıyı bulmak için UserManager sınıfının FindByEmailAsync metodu çağrılır. Bu metod, veritabanında belirtilen e-posta adresine sahip kullanıcıyı arar ve eğer bulunursa kullanıcı nesnesini döndürür. Eğer kullanıcı bulunamazsa, null değer döndürülür ve uygun hata mesajı iletilir.
            }

            if (kullanici == null) // Eğer kullanıcı doğrulanamazsa veya bulunamazsa, MCP aracının çalıştığı ortamda yetkisiz erişim durumu oluşur. Bu durumda, null değer ve uygun hata mesajı döndürülür. MCP araçları bu durumda kullanıcıya yetkisiz erişim olduğunu bildirir ve işlemleri gerçekleştiremez.
            {
                return (null, "Yetkisiz erişim (401): Kullanıcı doğrulanamadı.");
            }

            var uyeMi = await _userManager.IsInRoleAsync(kullanici, "Uye"); // UserManager sınıfının IsInRoleAsync metodu, doğrulanan kullanıcının belirli bir role (bu durumda "Uye" rolü) sahip olup olmadığını kontrol eder. Eğer kullanıcı "Uye" rolüne sahipse, bu metod true döner ve MCP aracının çalışmasına izin verilir. Eğer kullanıcı bu role sahip değilse, MCP aracının çalışması engellenir ve uygun hata mesajı döndürülür.
            if (!uyeMi)
            {
                return (null, "Yetkisiz erişim (403): Bu araç yalnızca 'Uye' (Hayvan Sahibi) rolündeki hesaplar içindir.");
            }

            return (kullanici, null);
        }

        // ==================== MCP ARAÇLARI (TOOLS) ====================

        [McpServerTool(Name = "klinikleri_listele")] // MCP sunucusuna ait bir araç (tool) olduğunu belirtir ve bu aracın adını "klinikleri_listele" olarak tanımlar. MCP istemcileri bu araç adını kullanarak sunucuya istek gönderebilir ve ilgili işlemi gerçekleştirebilir. Bu attribute, MCP sunucusunun bu metodun bir araç olduğunu anlamasını sağlar ve ilgili yapılandırmaları yapmasına olanak tanır.
        [Description("Sistemdeki aktif veteriner kliniklerini, adreslerini, çalışma saatlerini ve sundukları hizmetleri (ID, süre, ücret) listeler.")] // MCP aracının açıklamasını belirtir. Bu açıklama, MCP istemcilerinde aracın ne işe yaradığını ve hangi bilgileri sunduğunu kullanıcıya anlatmak için kullanılır. Açıklama, aracın işlevselliğini ve kullanım amacını net bir şekilde ifade eder.
        public async Task<string> KlinikleriListeleAsync(
            [Description("İsteğe bağlı klinik adı veya adres arama kelimesi")] string? arama = null) // MCP aracının parametresini belirtir ve bu parametrenin açıklamasını sağlar. Bu parametre, kullanıcı tarafından isteğe bağlı olarak klinik adı veya adres arama kelimesi girilmesini sağlar. Eğer kullanıcı bu parametreyi boş bırakırsa, tüm klinikler listelenir. MCP istemcileri bu parametreyi kullanarak sunucuya istek gönderebilir ve ilgili klinikleri filtreleyebilir.
        {
            var klinikler = await _apiRaporService.KlinikleriFiltreleAsync(arama, null); // IApiRaporService servisinin KlinikleriFiltreleAsync metodunu çağırır ve kliniklerin filtrelenmiş listesini alır. Bu metod, isteğe bağlı olarak klinik adı veya adres arama kelimesine göre klinikleri filtreler ve sonuçları döndürür. MCP aracının çalıştığı ortamda bu servis aracılığıyla klinik verilerine erişilir ve kullanıcıya sunulur.
            return JsonSerializer.Serialize(klinikler, JsonAyarlari); // Filtrelenmiş klinik listesini JSON formatında serileştirir ve MCP istemcisine döndürür. JsonSerializer.Serialize metodu, klinik verilerini JSON formatına dönüştürür ve JsonAyarlari ile belirtilen ayarları kullanır. Bu sayede MCP istemcileri, klinik verilerini kolayca okuyabilir ve işleyebilir.
        }

        [McpServerTool(Name = "uygun_saatler")] // MCP sunucusuna ait bir araç (tool) olduğunu belirtir ve bu aracın adını "uygun_saatler" olarak tanımlar. MCP istemcileri bu araç adını kullanarak sunucuya istek gönderebilir ve ilgili işlemi gerçekleştirebilir. Bu attribute, MCP sunucusunun bu metodun bir araç olduğunu anlamasını sağlar ve ilgili yapılandırmaları yapmasına olanak tanır.
        [Description("Belirli bir veteriner hekim, hizmet ve tarih (YYYY-AA-GG) için uygun randevu saat aralıklarını hesaplar.")] // MCP aracının açıklamasını belirtir. Bu açıklama, MCP istemcilerinde aracın ne işe yaradığını ve hangi bilgileri sunduğunu kullanıcıya anlatmak için kullanılır. Açıklama, aracın işlevselliğini ve kullanım amacını net bir şekilde ifade eder.
        public async Task<string> UygunSaatlerAsync(
            [Description("Veteriner hekimin ID numarası")] int veterinerHekimId,
            [Description("Alınmak istenen hizmetin ID numarası")] int hizmetId,
            [Description("Randevu tarihi (YYYY-AA-GG formatında, örn: 2026-12-05)")] string tarih) // MCP aracının parametrelerini belirtir ve bu parametrelerin açıklamalarını sağlar. Bu parametreler, kullanıcı tarafından veteriner hekimin ID numarası, alınmak istenen hizmetin ID numarası ve randevu tarihi (YYYY-AA-GG formatında) girilmesini sağlar. MCP istemcileri bu parametreleri kullanarak sunucuya istek gönderebilir ve ilgili uygun saatleri hesaplayabilir.
        {
            if (!DateOnly.TryParse(tarih, out var parsedTarih)) // Tarih parametresini DateOnly türüne dönüştürmeye çalışır. Eğer tarih formatı geçersizse, MCP aracının çalıştığı ortamda uygun hata mesajı döndürülür. DateOnly.TryParse metodu, belirtilen tarih formatına uygun olup olmadığını kontrol eder ve geçerli bir tarih ise parsedTarih değişkenine atar. Eğer tarih formatı geçersizse, false döner ve uygun hata mesajı iletilir.
            {
                return JsonSerializer.Serialize(new
                {
                    basarili = false,
                    mesaj = "Geçersiz tarih formatı. Lütfen YYYY-AA-GG formatında girin."
                }, JsonAyarlari); // Geçersiz tarih formatı durumunda, MCP aracının çalıştığı ortamda JSON formatında bir hata mesajı döndürülür. JsonSerializer.Serialize metodu, hata mesajını JSON formatına dönüştürür ve JsonAyarlari ile belirtilen ayarları kullanır. Bu sayede MCP istemcileri, hata mesajını kolayca okuyabilir ve kullanıcıya iletebilir.
            }

            var sonuc = await _randevuService.UygunSaatleriHesaplaAsync(
                veterinerHekimId, hizmetId, parsedTarih); // IRandevuService servisinin UygunSaatleriHesaplaAsync metodunu çağırır ve belirli bir veteriner hekim, hizmet ve tarih için uygun randevu saat aralıklarını hesaplar. Bu metod, veritabanında veteriner hekimin çalışma saatlerini, hizmet süresini ve mevcut randevuları dikkate alarak uygun saatleri belirler ve sonuçları döndürür. MCP aracının çalıştığı ortamda bu servis aracılığıyla uygun saatler hesaplanır ve kullanıcıya sunulur.

            return JsonSerializer.Serialize(new
            {
                basarili = sonuc.Basarili,
                mesaj = sonuc.Mesaj,
                saatler = sonuc.Saatler
            }, JsonAyarlari);
        }

        [McpServerTool(Name = "asi_takvimi")] // MCP sunucusuna ait bir araç (tool) olduğunu belirtir ve bu aracın adını "asi_takvimi" olarak tanımlar. MCP istemcileri bu araç adını kullanarak sunucuya istek gönderebilir ve ilgili işlemi gerçekleştirebilir. Bu attribute, MCP sunucusunun bu metodun bir araç olduğunu anlamasını sağlar ve ilgili yapılandırmaları yapmasına olanak tanır.
        [Description("Yetkili kullanıcının sahip olduğu evcil hayvanları, ID bilgilerini, geçmiş aşı kayıtlarını ve yaklaşan sonraki doz tarihlerini getirir.")] // MCP aracının açıklamasını belirtir. Bu açıklama, MCP istemcilerinde aracın ne işe yaradığını ve hangi bilgileri sunduğunu kullanıcıya anlatmak için kullanılır. Açıklama, aracın işlevselliğini ve kullanım amacını net bir şekilde ifade eder.
        public async Task<string> AsiTakvimiAsync() // AsiTakvimiAsync metodu, yetkili kullanıcının sahip olduğu evcil hayvanları, geçmiş aşı kayıtlarını ve yaklaşan sonraki doz tarihlerini getirir. Bu metod, MCP aracının çalıştığı ortamda kullanıcı doğrulaması yapar ve kullanıcıya ait evcil hayvan bilgilerini JSON formatında döndürür. MCP istemcileri bu aracı kullanarak kullanıcıya ait aşı takvimini görüntüleyebilir.
        {
            var (kullanici, hata) = await YetkiliUyeGetirAsync(); // YetkiliUyeGetirAsync metodunu çağırarak, MCP aracını kullanan kullanıcının yetkili bir "Uye" (Hayvan Sahibi) olup olmadığını kontrol eder ve kullanıcı bilgilerini alır. Eğer kullanıcı doğrulanamazsa veya yetkili değilse, uygun hata mesajı döndürülür.
            if (kullanici == null)
            {
                return JsonSerializer.Serialize(new { basarili = false, mesaj = hata }, JsonAyarlari);
            }

            // Kullanıcının sahip olduğu evcil hayvanları ve aşı kayıtlarını getirir. IHayvanService servisinin KullanicininHayvanlariniGetirAsync metodunu çağırır ve kullanıcının sahip olduğu evcil hayvanların listesini alır. Bu metod, veritabanında kullanıcının sahip olduğu hayvanları sorgular ve ilgili bilgileri döndürür. MCP aracının çalıştığı ortamda bu servis aracılığıyla kullanıcıya ait evcil hayvan bilgilerine erişilir ve kullanıcıya sunulur.
            var hayvanlar = await _hayvanService.KullanicininHayvanlariniGetirAsync(kullanici.Id);

            var sonuc = hayvanlar.Select(h => new
            {
                evcilHayvanId = h.Id,
                ad = h.Ad,
                tur = h.Tur,
                irk = h.Irk,
                asiKayitlari = h.AsiKayitlari
                    .OrderByDescending(a => a.YapildigiTarih)
                    .Select(a => new
                    {
                        asiAdi = a.AsiAdi,
                        yapildigiTarih = a.YapildigiTarih.ToString("yyyy-MM-dd"),
                        sonrakiDozTarihi = a.SonrakiDozTarihi?.ToString("yyyy-MM-dd") ?? "Tek doz / Belirtilmemiş",
                        kaynak = a.VeterinerOnayliMi ? "Klinik Onaylı Resmi Kayıt" : "Sahip Beyanı"
                    })
            });

            return JsonSerializer.Serialize(new
            {
                basarili = true,
                sahip = $"{kullanici.Ad} {kullanici.Soyad}",
                evcilHayvanlar = sonuc
            }, JsonAyarlari);
        }

        [McpServerTool(Name = "randevu_olustur")] // MCP sunucusuna ait bir araç (tool) olduğunu belirtir ve bu aracın adını "randevu_olustur" olarak tanımlar. MCP istemcileri bu araç adını kullanarak sunucuya istek gönderebilir ve ilgili işlemi gerçekleştirebilir. Bu attribute, MCP sunucusunun bu metodun bir araç olduğunu anlamasını sağlar ve ilgili yapılandırmaları yapmasına olanak tanır.
        [Description("Yetkili kullanıcının kendi evcil hayvanı için çakışma ve mesai kontrollerini yaparak yeni bir veteriner randevusu oluşturur.")] // MCP aracının açıklamasını belirtir. Bu açıklama, MCP istemcilerinde aracın ne işe yaradığını ve hangi bilgileri sunduğunu kullanıcıya anlatmak için kullanılır. Açıklama, aracın işlevselliğini ve kullanım amacını net bir şekilde ifade eder.
        public async Task<string> RandevuOlusturAsync(
            [Description("Kullanıcının evcil hayvanının ID numarası")] int evcilHayvanId,
            [Description("Klinik ID numarası")] int klinikId,
            [Description("Hizmet ID numarası")] int hizmetId,
            [Description("Veteriner hekim ID numarası")] int veterinerHekimId,
            [Description("Randevu tarihi (YYYY-AA-GG formatında, örn: 2026-12-05)")] string tarih,
            [Description("Randevu başlangıç saati (SS:dd formatında, örn: 10:30)")] string baslangicSaati)
        {
            var (kullanici, hata) = await YetkiliUyeGetirAsync();
            if (kullanici == null)
            {
                return JsonSerializer.Serialize(new { basarili = false, mesaj = hata }, JsonAyarlari);
            }

            if (!DateOnly.TryParse(tarih, out var parsedTarih))
            {
                return JsonSerializer.Serialize(new { basarili = false, mesaj = "Geçersiz tarih formatı (YYYY-AA-GG olmalı)." }, JsonAyarlari);
            }

            if (!TimeOnly.TryParse(baslangicSaati, out var parsedSaat))
            {
                return JsonSerializer.Serialize(new { basarili = false, mesaj = "Geçersiz saat formatı (SS:dd olmalı)." }, JsonAyarlari);
            }

            var model = new RandevuOlusturViewModel
            {
                EvcilHayvanId = evcilHayvanId,
                KlinikId = klinikId,
                HizmetId = hizmetId,
                VeterinerHekimId = veterinerHekimId,
                Tarih = parsedTarih,
                BaslangicSaati = parsedSaat
            };

            var sonuc = await _randevuService.RandevuOlusturAsync(model, kullanici.Id);

            return JsonSerializer.Serialize(new
            {
                basarili = sonuc.Basarili,
                mesaj = sonuc.Mesaj
            }, JsonAyarlari);
        }

        [McpServerTool(Name = "randevularim")] // MCP sunucusuna ait bir araç (tool) olduğunu belirtir ve bu aracın adını "randevularim" olarak tanımlar. MCP istemcileri bu araç adını kullanarak sunucuya istek gönderebilir ve ilgili işlemi gerçekleştirebilir. Bu attribute, MCP sunucusunun bu metodun bir araç olduğunu anlamasını sağlar ve ilgili yapılandırmaları yapmasına olanak tanır.
        [Description("Yetkili kullanıcının mevcut ve geçmiş tüm randevularını durumlarıyla birlikte listeler.")] // MCP aracının açıklamasını belirtir. Bu açıklama, MCP istemcilerinde aracın ne işe yaradığını ve hangi bilgileri sunduğunu kullanıcıya anlatmak için kullanılır. Açıklama, aracın işlevselliğini ve kullanım amacını net bir şekilde ifade eder.
        public async Task<string> RandevularimAsync()
        {
            var (kullanici, hata) = await YetkiliUyeGetirAsync();
            if (kullanici == null)
            {
                return JsonSerializer.Serialize(new { basarili = false, mesaj = hata }, JsonAyarlari);
            }

            var randevular = await _apiRaporService.KullaniciRandevulariniDtoGetirAsync(kullanici.Id, null);
            return JsonSerializer.Serialize(new
            {
                basarili = true,
                randevular
            }, JsonAyarlari);
        }
    }
}