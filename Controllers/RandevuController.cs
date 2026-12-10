using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Models.ViewModels;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Controllers
{
    // Üyenin randevu işlemleri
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

        public async Task<IActionResult> Index()
        {
            var randevular = await _randevuService.UyeninRandevulariniGetirAsync(AktifKullaniciId());
            return View(randevular);
        }

        // Hayvanı olmayan üye randevu alamaz
        [HttpGet]
        public async Task<IActionResult> Al(int? klinikId)
        {
            var hayvanlar = await _hayvanService.KullanicininHayvanlariniGetirAsync(AktifKullaniciId());
            if (!hayvanlar.Any())
            {
                TempData["Hata"] = "Randevu alabilmek için önce en az bir evcil hayvan eklemelisiniz.";
                return RedirectToAction("Ekle", "Hayvan");
            }

            await DropdownlariDoldurAsync(hayvanlar);
            return View(new RandevuOlusturViewModel { KlinikId = klinikId ?? 0 });
        }

        // İş kuralları serviste kontrol edilir, hata mesajı forma yazılır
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

        // Randevu silinmez, iptal durumuna alınır
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IptalEt(int id)
        {
            var sonuc = await _randevuService.UyeRandevuIptalEtAsync(id, AktifKullaniciId());
            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Index));
        }


        // Aşağıdaki üç metot sayfadaki JavaScript'e JSON döner (klinik -> hizmet -> hekim -> saat)
        [HttpGet]
        public async Task<IActionResult> KliniginHizmetleri(int klinikId)
        {
            var hizmetler = await _randevuService.KliniginHizmetleriniGetirAsync(klinikId);
            return Json(hizmetler.Select(h => new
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
            var hekimler = await _randevuService.HizmetiVerenHekimleriGetirAsync(klinikId, hizmetId);
            return Json(hekimler.Select(v => new
            {
                id = v.Id,
                adSoyad = $"Vet. Hek. {v.Ad} {v.Soyad}",
                uzmanlik = v.UzmanlikAlani
            }));
        }

        // haricRandevuId: ertelerken randevunun kendi saati dolu sayılmasın
        [HttpGet]
        public async Task<IActionResult> UygunSaatler(int veterinerHekimId, int hizmetId, DateOnly tarih, int? haricRandevuId = null)
        {
            // Randevu bu üyeye ait değilse parametre yok sayılır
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

        // Formdaki açılır listeler
        private async Task DropdownlariDoldurAsync(List<EvcilHayvan> hayvanlar)
        {
            ViewBag.Hayvanlar = new SelectList(hayvanlar, "Id", "Ad");
            var klinikler = await _klinikService.TumKlinikleriGetirAsync();
            ViewBag.Klinikler = new SelectList(klinikler, "Id", "Ad");
        }
    }
}