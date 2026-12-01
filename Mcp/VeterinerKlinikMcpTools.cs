using System.ComponentModel;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using ModelContextProtocol.Server;
using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Models.ViewModels;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Mcp
{
    [McpServerToolType]
    public class VeterinerKlinikMcpTools
    {
        private readonly IRandevuService _randevuService;
        private readonly IHayvanService _hayvanService;
        private readonly IApiRaporService _apiRaporService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<AppUser> _userManager;
        private readonly IConfiguration _configuration;

        private static readonly JsonSerializerOptions JsonAyarlari = new()
        {
            WriteIndented = true
        };

        public VeterinerKlinikMcpTools(
            IRandevuService randevuService,
            IHayvanService hayvanService,
            IApiRaporService apiRaporService,
            IHttpContextAccessor httpContextAccessor,
            UserManager<AppUser> userManager,
            IConfiguration configuration)
        {
            _randevuService = randevuService;
            _hayvanService = hayvanService;
            _apiRaporService = apiRaporService;
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
            _configuration = configuration;
        }

        // ==================== YETKİLENDİRME YARDIMCISI ====================

        private async Task<(AppUser? Kullanici, string? Hata)> YetkiliUyeGetirAsync()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null)
            {
                return (null, "HTTP bağlamı bulunamadı.");
            }

            AppUser? kullanici = null;

            // 1. Tarayıcı oturumu (Cookie) varsa doğrudan kullanıcıyı al
            if (httpContext.User?.Identity?.IsAuthenticated == true)
            {
                kullanici = await _userManager.GetUserAsync(httpContext.User);
            }
            else
            {
                // 2. Harici MCP istemcisi (MCP Inspector / Claude Desktop) başlık kontrolü
                var beklenenAnahtar = _configuration["Mcp:ApiKey"];
                var gelenAnahtar = httpContext.Request.Headers["X-Mcp-Api-Key"].ToString();
                var gelenEmail = httpContext.Request.Headers["X-Kullanici-Email"].ToString();

                if (string.IsNullOrWhiteSpace(beklenenAnahtar) || gelenAnahtar != beklenenAnahtar)
                {
                    return (null, "Yetkisiz erişim (401): Geçerli oturum veya X-Mcp-Api-Key başlığı gereklidir.");
                }

                if (string.IsNullOrWhiteSpace(gelenEmail))
                {
                    return (null, "Yetkisiz erişim (401): X-Kullanici-Email başlığı eksik.");
                }

                kullanici = await _userManager.FindByEmailAsync(gelenEmail.Trim());
            }

            if (kullanici == null)
            {
                return (null, "Yetkisiz erişim (401): Kullanıcı doğrulanamadı.");
            }

            var uyeMi = await _userManager.IsInRoleAsync(kullanici, "Uye");
            if (!uyeMi)
            {
                return (null, "Yetkisiz erişim (403): Bu araç yalnızca 'Uye' (Hayvan Sahibi) rolündeki hesaplar içindir.");
            }

            return (kullanici, null);
        }

        // ==================== MCP ARAÇLARI (TOOLS) ====================

        [McpServerTool(Name = "klinikleri_listele")]
        [Description("Sistemdeki aktif veteriner kliniklerini, adreslerini, çalışma saatlerini ve sundukları hizmetleri (ID, süre, ücret) listeler.")]
        public async Task<string> KlinikleriListeleAsync(
            [Description("İsteğe bağlı klinik adı veya adres arama kelimesi")] string? arama = null)
        {
            var klinikler = await _apiRaporService.KlinikleriFiltreleAsync(arama, null);
            return JsonSerializer.Serialize(klinikler, JsonAyarlari);
        }

        [McpServerTool(Name = "uygun_saatler")]
        [Description("Belirli bir veteriner hekim, hizmet ve tarih (YYYY-AA-GG) için uygun randevu saat aralıklarını hesaplar.")]
        public async Task<string> UygunSaatlerAsync(
            [Description("Veteriner hekimin ID numarası")] int veterinerHekimId,
            [Description("Alınmak istenen hizmetin ID numarası")] int hizmetId,
            [Description("Randevu tarihi (YYYY-AA-GG formatında, örn: 2026-12-05)")] string tarih)
        {
            if (!DateOnly.TryParse(tarih, out var parsedTarih))
            {
                return JsonSerializer.Serialize(new
                {
                    basarili = false,
                    mesaj = "Geçersiz tarih formatı. Lütfen YYYY-AA-GG formatında girin."
                }, JsonAyarlari);
            }

            var sonuc = await _randevuService.UygunSaatleriHesaplaAsync(
                veterinerHekimId, hizmetId, parsedTarih);

            return JsonSerializer.Serialize(new
            {
                basarili = sonuc.Basarili,
                mesaj = sonuc.Mesaj,
                saatler = sonuc.Saatler
            }, JsonAyarlari);
        }

        [McpServerTool(Name = "asi_takvimi")]
        [Description("Yetkili kullanıcının sahip olduğu evcil hayvanları, ID bilgilerini, geçmiş aşı kayıtlarını ve yaklaşan sonraki doz tarihlerini getirir.")]
        public async Task<string> AsiTakvimiAsync()
        {
            var (kullanici, hata) = await YetkiliUyeGetirAsync();
            if (kullanici == null)
            {
                return JsonSerializer.Serialize(new { basarili = false, mesaj = hata }, JsonAyarlari);
            }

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

        [McpServerTool(Name = "randevu_olustur")]
        [Description("Yetkili kullanıcının kendi evcil hayvanı için çakışma ve mesai kontrollerini yaparak yeni bir veteriner randevusu oluşturur.")]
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

        [McpServerTool(Name = "randevularim")]
        [Description("Yetkili kullanıcının mevcut ve geçmiş tüm randevularını durumlarıyla birlikte listeler.")]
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