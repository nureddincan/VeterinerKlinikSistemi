using System.ComponentModel; // System.ComponentModel ad alanı, Windows Forms ve WPF uygulamalarında kullanılan bileşenlerin özelliklerini ve davranışlarını tanımlamak için kullanılır. Bu alan, özellikle veri bağlama, özelliklerin görüntülenmesi ve düzenlenmesi gibi konularda kullanılır.
using System.Security.Claims; // ClaimsPrincipal: isteği yapan (anahtarın sahibi) kullanıcının kimliği
using System.Text.Encodings.Web;
using System.Text.Json; // System.Text.Json ad alanı, JSON verilerini işlemek için kullanılan sınıfları içerir. Bu alan, JSON verilerini serileştirme (serialize) ve serileştirilmiş JSON verilerini nesnelere dönüştürme (deserialize) işlemlerini gerçekleştirmek için kullanılır. JsonSerializer sınıfı, bu işlemleri kolaylaştırmak için çeşitli yöntemler sunar.
using System.Text.Unicode;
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
        private readonly UserManager<AppUser> _userManager; // UserManager<AppUser>, ASP.NET Core Identity framework'ü tarafından sağlanan bir kullanıcı yönetim sınıfıdır. Bu sınıf, kullanıcıların oluşturulması, güncellenmesi, silinmesi, şifre yönetimi ve rol atamaları gibi işlemleri gerçekleştirmek için kullanılır. MCP araçları bu sınıf aracılığıyla kullanıcı hesaplarını yönetebilir ve doğrulama işlemlerini gerçekleştirebilir.

        private static readonly JsonSerializerOptions JsonAyarlari = new() // JsonSerializerOptions, JSON serileştirme ve serileştirilmiş JSON verilerini nesnelere dönüştürme işlemlerini yapılandırmak için kullanılan bir sınıftır. Bu örnekte, JsonAyarlari adında bir JsonSerializerOptions nesnesi oluşturulmuş ve WriteIndented özelliği true olarak ayarlanmıştır. Bu, JSON çıktısının daha okunabilir olması için girintili (indented) formatta yazılmasını sağlar. MCP araçları bu ayarları kullanarak JSON verilerini serileştirebilir ve daha anlaşılır bir şekilde sunabilir.
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All) // Türkçe karakterler \u kodu yerine doğrudan yazılır
        };

        public VeterinerKlinikMcpTools(
            IRandevuService randevuService,
            IHayvanService hayvanService,
            IApiRaporService apiRaporService,
            UserManager<AppUser> userManager) // Araçların kullandığı servisler web sayfaları ve REST API ile ortaktır
        {
            _randevuService = randevuService;
            _hayvanService = hayvanService;
            _apiRaporService = apiRaporService;
            _userManager = userManager;
        }

        // Kimlik doğrulama Program.cs + McpAnahtarDogrulama tarafından yapılır.
        // Araçlara gelen ClaimsPrincipal parametresini MCP SDK doldurur; yapay zekâ bu parametreyi göremez ve değiştiremez.

        // ==================== MCP ARAÇLARI (TOOLS) ====================

        [McpServerTool(Name = "klinikleri_listele")] // MCP sunucusuna ait bir araç (tool) olduğunu belirtir ve bu aracın adını "klinikleri_listele" olarak tanımlar. MCP istemcileri bu araç adını kullanarak sunucuya istek gönderebilir ve ilgili işlemi gerçekleştirebilir. Bu attribute, MCP sunucusunun bu metodun bir araç olduğunu anlamasını sağlar ve ilgili yapılandırmaları yapmasına olanak tanır.
        [Description("Sistemdeki aktif veteriner kliniklerini, adreslerini, çalışma saatlerini ve sundukları hizmetleri (ID, süre, ücret) listeler.")] // MCP aracının açıklamasını belirtir. Bu açıklama, MCP istemcilerinde aracın ne işe yaradığını ve hangi bilgileri sunduğunu kullanıcıya anlatmak için kullanılır. Açıklama, aracın işlevselliğini ve kullanım amacını net bir şekilde ifade eder.
        public async Task<string> KlinikleriListeleAsync(
            [Description("İsteğe bağlı klinik adı veya adres arama kelimesi")] string arama = "") // MCP aracının parametresini belirtir ve bu parametrenin açıklamasını sağlar. Bu parametre, kullanıcı tarafından isteğe bağlı olarak klinik adı veya adres arama kelimesi girilmesini sağlar. Eğer kullanıcı bu parametreyi boş bırakırsa, tüm klinikler listelenir. MCP istemcileri bu parametreyi kullanarak sunucuya istek gönderebilir ve ilgili klinikleri filtreleyebilir.
        {
            var klinikler = await _apiRaporService.KlinikleriFiltreleAsync(arama, null); // IApiRaporService servisinin KlinikleriFiltreleAsync metodunu çağırır ve kliniklerin filtrelenmiş listesini alır. Bu metod, isteğe bağlı olarak klinik adı veya adres arama kelimesine göre klinikleri filtreler ve sonuçları döndürür. MCP aracının çalıştığı ortamda bu servis aracılığıyla klinik verilerine erişilir ve kullanıcıya sunulur.
            return JsonSerializer.Serialize(klinikler, JsonAyarlari); // Filtrelenmiş klinik listesini JSON formatında serileştirir ve MCP istemcisine döndürür. JsonSerializer.Serialize metodu, klinik verilerini JSON formatına dönüştürür ve JsonAyarlari ile belirtilen ayarları kullanır. Bu sayede MCP istemcileri, klinik verilerini kolayca okuyabilir ve işleyebilir.
        }

        [McpServerTool(Name = "uygun_saatler")] // MCP sunucusuna ait bir araç (tool) olduğunu belirtir ve bu aracın adını "uygun_saatler" olarak tanımlar. MCP istemcileri bu araç adını kullanarak sunucuya istek gönderebilir ve ilgili işlemi gerçekleştirebilir. Bu attribute, MCP sunucusunun bu metodun bir araç olduğunu anlamasını sağlar ve ilgili yapılandırmaları yapmasına olanak tanır.
        [Description("Bir hizmet ve tarih için o gün boş saati olan veteriner hekimleri ve saatlerini listeler. Randevu oluşturmadan önce çağrılır; hizmetId klinikleri_listele aracından alınır.")]
        public async Task<string> UygunSaatlerAsync(
            [Description("Alınmak istenen hizmetin ID numarası")] int hizmetId,
            [Description("Randevu tarihi (YYYY-AA-GG formatında, örn: 2026-12-14)")] string tarih)
        {
            if (!DateOnly.TryParse(tarih, out var parsedTarih))
            {
                return JsonSerializer.Serialize(new
                {
                    basarili = false,
                    mesaj = "Geçersiz tarih formatı. Lütfen YYYY-AA-GG formatında girin."
                }, JsonAyarlari);
            }

            // Önce bu hizmeti veren ve o gün çalışan hekimler bulunur (REST API ile aynı servis)
            var adaylar = await _apiRaporService.VeterinerleriFiltreleAsync(null, null, hizmetId, parsedTarih.DayOfWeek);

            var hekimler = new List<object>();
            foreach (var hekim in adaylar)
            {
                // Boş saatler web sayfasındaki ile aynı kurallarla hesaplanır
                var sonuc = await _randevuService.UygunSaatleriHesaplaAsync(hekim.Id, hizmetId, parsedTarih);
                var bosSaatler = sonuc.Saatler.Where(x => x.MusaitMi).Select(x => x.Baslangic).ToList();

                if (bosSaatler.Count > 0)
                {
                    hekimler.Add(new
                    {
                        veterinerHekimId = hekim.Id,
                        hekim = hekim.AdSoyad,
                        klinikId = hekim.KlinikId,
                        klinik = hekim.KlinikAdi,
                        bosBaslangicSaatleri = bosSaatler
                    });
                }
            }

            return JsonSerializer.Serialize(new
            {
                basarili = hekimler.Count > 0,
                mesaj = hekimler.Count > 0
                    ? "Uygun hekimler listelendi."
                    : "Bu hizmet için seçilen tarihte boş saati olan hekim yok.",
                hekimler
            }, JsonAyarlari);
        }

        [McpServerTool(Name = "asi_takvimi")] // MCP sunucusuna ait bir araç (tool) olduğunu belirtir ve bu aracın adını "asi_takvimi" olarak tanımlar. MCP istemcileri bu araç adını kullanarak sunucuya istek gönderebilir ve ilgili işlemi gerçekleştirebilir. Bu attribute, MCP sunucusunun bu metodun bir araç olduğunu anlamasını sağlar ve ilgili yapılandırmaları yapmasına olanak tanır.
        [Description("Yetkili kullanıcının sahip olduğu evcil hayvanları, ID bilgilerini, geçmiş aşı kayıtlarını ve yaklaşan sonraki doz tarihlerini getirir.")] // MCP aracının açıklamasını belirtir. Bu açıklama, MCP istemcilerinde aracın ne işe yaradığını ve hangi bilgileri sunduğunu kullanıcıya anlatmak için kullanılır. Açıklama, aracın işlevselliğini ve kullanım amacını net bir şekilde ifade eder.
        public async Task<string> AsiTakvimiAsync(ClaimsPrincipal user) // Yalnızca anahtarın sahibi olan üyenin hayvanlarını ve aşı kayıtlarını getirir
        {
            var kullanici = (await _userManager.GetUserAsync(user))!;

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
        [Description("Yetkili kullanıcının kendi evcil hayvanı için çakışma ve mesai kontrollerini yaparak yeni bir veteriner randevusu oluşturur. Randevu Bekliyor durumunda oluşur; oluşturulamazsa nedeni mesajda yazar.")] // MCP aracının açıklamasını belirtir. Bu açıklama, MCP istemcilerinde aracın ne işe yaradığını ve hangi bilgileri sunduğunu kullanıcıya anlatmak için kullanılır. Açıklama, aracın işlevselliğini ve kullanım amacını net bir şekilde ifade eder.
        public async Task<string> RandevuOlusturAsync(
            ClaimsPrincipal user,
            [Description("Evcil hayvanın ID numarası (asi_takvimi aracından)")] int evcilHayvanId,
            [Description("Klinik ID numarası (uygun_saatler aracından)")] int klinikId,
            [Description("Hizmet ID numarası (klinikleri_listele aracından)")] int hizmetId,
            [Description("Veteriner hekim ID numarası (uygun_saatler aracından)")] int veterinerHekimId,
            [Description("Randevu tarihi (YYYY-AA-GG formatında, örn: 2026-12-14)")] string tarih,
            [Description("Randevu başlangıç saati (SS:dd formatında, örn: 10:30)")] string baslangicSaati)
        {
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

            var sonuc = await _randevuService.RandevuOlusturAsync(model, _userManager.GetUserId(user)!);

            return JsonSerializer.Serialize(new
            {
                basarili = sonuc.Basarili,
                mesaj = sonuc.Mesaj
            }, JsonAyarlari);
        }

        [McpServerTool(Name = "randevularim")] // MCP sunucusuna ait bir araç (tool) olduğunu belirtir ve bu aracın adını "randevularim" olarak tanımlar. MCP istemcileri bu araç adını kullanarak sunucuya istek gönderebilir ve ilgili işlemi gerçekleştirebilir. Bu attribute, MCP sunucusunun bu metodun bir araç olduğunu anlamasını sağlar ve ilgili yapılandırmaları yapmasına olanak tanır.
        [Description("Yetkili kullanıcının mevcut ve geçmiş tüm randevularını durumlarıyla birlikte listeler.")] // MCP aracının açıklamasını belirtir. Bu açıklama, MCP istemcilerinde aracın ne işe yaradığını ve hangi bilgileri sunduğunu kullanıcıya anlatmak için kullanılır. Açıklama, aracın işlevselliğini ve kullanım amacını net bir şekilde ifade eder.
        public async Task<string> RandevularimAsync(ClaimsPrincipal user)
        {

            var randevular = await _apiRaporService.KullaniciRandevulariniDtoGetirAsync(_userManager.GetUserId(user)!, null);
            return JsonSerializer.Serialize(new
            {
                basarili = true,
                randevular
            }, JsonAyarlari);
        }
    }
}