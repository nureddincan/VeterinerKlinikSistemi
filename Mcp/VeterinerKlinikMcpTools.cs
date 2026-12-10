using System.ComponentModel;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using Microsoft.AspNetCore.Identity;
using ModelContextProtocol.Server;
using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Models.ViewModels;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Mcp
{
    // MCP araçları: yapay zeka asistanının çağırabildiği metotlar
    [McpServerToolType]
    public class VeterinerKlinikMcpTools
    {
        private readonly IRandevuService _randevuService;
        private readonly IHayvanService _hayvanService;
        private readonly IApiRaporService _apiRaporService;
        private readonly UserManager<AppUser> _userManager;

        // Türkçe karakterler JSON'da bozulmasın
        private static readonly JsonSerializerOptions JsonAyarlari = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
        };

        public VeterinerKlinikMcpTools(
            IRandevuService randevuService,
            IHayvanService hayvanService,
            IApiRaporService apiRaporService,
            UserManager<AppUser> userManager)
        {
            _randevuService = randevuService;
            _hayvanService = hayvanService;
            _apiRaporService = apiRaporService;
            _userManager = userManager;
        }



        // Description metinlerini asistan okuyup hangi aracı çağıracağına karar verir
        [McpServerTool(Name = "klinikleri_listele")]
        [Description("Sistemdeki aktif veteriner kliniklerini, adreslerini, çalışma saatlerini ve sundukları hizmetleri (ID, süre, ücret) listeler.")]
        public async Task<string> KlinikleriListeleAsync(
            [Description("İsteğe bağlı klinik adı veya adres arama kelimesi")] string arama = "")
        {
            var klinikler = await _apiRaporService.KlinikleriFiltreleAsync(arama, null);
            return JsonSerializer.Serialize(klinikler, JsonAyarlari);
        }

        // Okuma aracı: boş hekim ve saatler
        [McpServerTool(Name = "uygun_saatler")]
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

            // Önce o hizmeti o gün veren hekimler bulunur, sonra boş saatleri hesaplanır
            var adaylar = await _apiRaporService.VeterinerleriFiltreleAsync(null, null, hizmetId, parsedTarih.DayOfWeek);

            var hekimler = new List<object>();
            foreach (var hekim in adaylar)
            {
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

        // Okuma aracı: user parametresi anahtarın sahibidir, başkasının verisi gelmez
        [McpServerTool(Name = "asi_takvimi")]
        [Description("Yetkili kullanıcının sahip olduğu evcil hayvanları, ID bilgilerini, geçmiş aşı kayıtlarını ve yaklaşan sonraki doz tarihlerini getirir.")]
        public async Task<string> AsiTakvimiAsync(ClaimsPrincipal user)
        {
            var kullanici = (await _userManager.GetUserAsync(user))!;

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

        // Yazma aracı: web ile aynı servisi kullandığı için aynı kurallar geçerli
        [McpServerTool(Name = "randevu_olustur")]
        [Description("Yetkili kullanıcının kendi evcil hayvanı için çakışma ve mesai kontrollerini yaparak yeni bir veteriner randevusu oluşturur. Randevu Bekliyor durumunda oluşur; oluşturulamazsa nedeni mesajda yazar.")]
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

        // Okuma aracı: üyenin randevuları
        [McpServerTool(Name = "randevularim")]
        [Description("Yetkili kullanıcının mevcut ve geçmiş tüm randevularını durumlarıyla birlikte listeler.")]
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