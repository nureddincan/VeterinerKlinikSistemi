using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Models.ViewModels;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Controllers
{
    [Authorize(Roles = "Uye")]
    public class RandevuController : Controller
    {
        private readonly IRandevuService _randevuService;
        private readonly IHayvanService _hayvanService;
        private readonly IKlinikYonetimService _klinikService;
        private readonly UserManager<AppUser> _userManager;

        public RandevuController(
            IRandevuService randevuService,
            IHayvanService hayvanService,
            IKlinikYonetimService klinikService,
            UserManager<AppUser> userManager)
        {
            _randevuService = randevuService;
            _hayvanService = hayvanService;
            _klinikService = klinikService;
            _userManager = userManager;
        }

        private string AktifKullaniciId() => _userManager.GetUserId(User)!;

        // Üyenin Tüm Randevuları
        public async Task<IActionResult> Index()
        {
            var randevular = await _randevuService.UyeninRandevulariniGetirAsync(AktifKullaniciId());
            return View(randevular);
        }

        // Randevu Alma Ekranı
        [HttpGet]
        public async Task<IActionResult> Al(int? klinikId)
        {
            // klinikId: ana sayfadaki klinik kartından gelindiyse o klinik önceden seçili gelir
            var hayvanlar = await _hayvanService.KullanicininHayvanlariniGetirAsync(AktifKullaniciId());
            if (!hayvanlar.Any())
            {
                TempData["Hata"] = "Randevu alabilmek için önce en az bir evcil hayvan eklemelisiniz.";
                return RedirectToAction("Ekle", "Hayvan");
            }

            await DropdownlariDoldurAsync(hayvanlar);
            return View(new RandevuOlusturViewModel { KlinikId = klinikId ?? 0 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Al(RandevuOlusturViewModel model)
        {
            var hayvanlar = await _hayvanService.KullanicininHayvanlariniGetirAsync(AktifKullaniciId());

            if (!ModelState.IsValid)
            {
                await DropdownlariDoldurAsync(hayvanlar);
                return View(model);
            }

            var sonuc = await _randevuService.RandevuOlusturAsync(model, AktifKullaniciId());
            if (!sonuc.Basarili)
            {
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
                await DropdownlariDoldurAsync(hayvanlar);
                return View(model);
            }

            TempData["Basari"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Index));
        }

        // Randevu Düzenleme Ekranı (Randevu Al formu düzenleme modunda kullanılır)
        [HttpGet]
        public async Task<IActionResult> Duzenle(int id)
        {
            var (model, mesaj) = await _randevuService.UyeRandevuDuzenleModeliGetirAsync(id, AktifKullaniciId());
            if (model == null)
            {
                TempData["Hata"] = mesaj;
                return RedirectToAction(nameof(Index));
            }

            var hayvanlar = await _hayvanService.KullanicininHayvanlariniGetirAsync(AktifKullaniciId());
            await DropdownlariDoldurAsync(hayvanlar);
            return View("Al", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(RandevuDuzenleViewModel model)
        {
            var hayvanlar = await _hayvanService.KullanicininHayvanlariniGetirAsync(AktifKullaniciId());

            if (!ModelState.IsValid)
            {
                await DropdownlariDoldurAsync(hayvanlar);
                return View("Al", model);
            }

            var sonuc = await _randevuService.UyeRandevuGuncelleAsync(model, AktifKullaniciId());
            if (!sonuc.Basarili)
            {
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
                await DropdownlariDoldurAsync(hayvanlar);
                return View("Al", model);
            }

            TempData["Basari"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IptalEt(int id)
        {
            var sonuc = await _randevuService.UyeRandevuIptalEtAsync(id, AktifKullaniciId());
            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Index));
        }

        // ==================== AJAX YARDIMCI UÇLARI ====================

        [HttpGet]
        public async Task<IActionResult> KliniginHizmetleri(int klinikId)
        {
            var hizmetler = await _randevuService.KliniginHizmetleriniGetirAsync(klinikId);
            return Json(hizmetler.Select(h => new // Belirli bir klinik için hizmetleri döndüren asenkron eylem yöntemi. Bu metod, klinik kimliği parametresini alır ve bu kriterlere göre hizmetleri filtreler. FromQuery özniteliği, parametrenin URL sorgu dizesinden alınacağını belirtir.
            {
                id = h.Id,
                ad = h.Ad,
                sureDakika = h.SureDakika,
                ucret = h.Ucret
            }));
        }

        [HttpGet]
        public async Task<IActionResult> HizmetinHekimleri(int klinikId, int hizmetId)
        {
            var hekimler = await _randevuService.HizmetiVerenHekimleriGetirAsync(klinikId, hizmetId); // Belirli bir klinik ve hizmet için veteriner hekimleri döndüren asenkron eylem yöntemi. Bu metod, klinik kimliği ve hizmet kimliği parametrelerini alır ve bu kriterlere göre veteriner hekimleri filtreler. FromQuery özniteliği, parametrelerin URL sorgu dizesinden alınacağını belirtir.
            return Json(hekimler.Select(v => new
            {
                id = v.Id,
                adSoyad = $"Vet. Hek. {v.Ad} {v.Soyad}",
                uzmanlik = v.UzmanlikAlani
            }));
        }

        [HttpGet]
        public async Task<IActionResult> UygunSaatler(int veterinerHekimId, int hizmetId, DateOnly tarih, int? haricRandevuId = null)
        {
            // Düzenleme modunda randevunun kendi saati "dolu" görünmesin. Yalnızca kullanıcının kendi
            // düzenlenebilir randevusu hariç tutulabilir (başka üyenin randevu ID'si yazılırsa yok sayılır).
            if (haricRandevuId.HasValue)
            {
                var (sahipliModel, _) = await _randevuService.UyeRandevuDuzenleModeliGetirAsync(
                    haricRandevuId.Value, AktifKullaniciId());
                if (sahipliModel == null)
                {
                    haricRandevuId = null;
                }
            }

            var sonuc = await _randevuService.UygunSaatleriHesaplaAsync(veterinerHekimId, hizmetId, tarih, haricRandevuId);
            return Json(new
            {
                basarili = sonuc.Basarili,
                mesaj = sonuc.Mesaj,
                saatler = sonuc.Saatler
            });
        }

        private async Task DropdownlariDoldurAsync(List<EvcilHayvan> hayvanlar)
        {
            ViewBag.Hayvanlar = new SelectList(hayvanlar, "Id", "Ad");
            var klinikler = await _klinikService.TumKlinikleriGetirAsync();
            ViewBag.Klinikler = new SelectList(klinikler, "Id", "Ad");
        }
    }
}