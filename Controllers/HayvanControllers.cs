using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Models.ViewModels;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Controllers
{
    // Evcil hayvan ve aşı işlemleri, yalnızca üyeler
    [Authorize(Roles = "Uye")]
    public class HayvanController : Controller
    {
        private readonly IHayvanService _hayvanService;
        private readonly UserManager<AppUser> _userManager;

        public HayvanController(IHayvanService hayvanService, UserManager<AppUser> userManager)
        {
            _hayvanService = hayvanService;
            _userManager = userManager;
        }

        // Giriş yapan üyenin Id'si; servis her sorguda bunu kullanır
        private string AktifKullaniciId() => _userManager.GetUserId(User)!;

        public async Task<IActionResult> Index()
        {
            var hayvanlar = await _hayvanService.KullanicininHayvanlariniGetirAsync(AktifKullaniciId());
            return View(hayvanlar);
        }

        // Başkasının hayvanı istenirse null döner, 404 verilir
        public async Task<IActionResult> Detay(int id)
        {
            var hayvan = await _hayvanService.HayvanDetayGetirAsync(id, AktifKullaniciId());
            if (hayvan == null)
            {
                return NotFound();
            }

            ViewBag.YeniAsiModel = new GecmisAsiBeyaniViewModel { EvcilHayvanId = hayvan.Id };
            return View(hayvan);
        }

        [HttpGet]
        public IActionResult Ekle()
        {
            return View(new EvcilHayvanFormViewModel());
        }

        // Doğrulama hatası varsa form geri gösterilir
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(EvcilHayvanFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var sonuc = await _hayvanService.HayvanEkleAsync(model, AktifKullaniciId());
            if (!sonuc.Basarili)
            {
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
                return View(model);
            }

            TempData["Basari"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Index));
        }

        // Formu mevcut bilgilerle doldurur
        [HttpGet]
        public async Task<IActionResult> Duzenle(int id)
        {
            var hayvan = await _hayvanService.HayvanDetayGetirAsync(id, AktifKullaniciId());
            if (hayvan == null)
            {
                return NotFound();
            }

            var model = new EvcilHayvanFormViewModel
            {
                Id = hayvan.Id,
                Ad = hayvan.Ad,
                Tur = hayvan.Tur,
                Irk = hayvan.Irk,
                DogumTarihi = hayvan.DogumTarihi,
                Kilo = hayvan.Kilo,
                MevcutFotoUrl = hayvan.FotoUrl
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(EvcilHayvanFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var sonuc = await _hayvanService.HayvanGuncelleAsync(model, AktifKullaniciId());
            if (!sonuc.Basarili)
            {
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
                return View(model);
            }

            TempData["Basari"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Index));
        }

        // Silme GET ile değil POST ile yapılır
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            var sonuc = await _hayvanService.HayvanSilAsync(id, AktifKullaniciId());
            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Index));
        }


        // Üyenin kendi geçmiş aşı girişi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AsiEkle(GecmisAsiBeyaniViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Hata"] = "Lütfen aşı bilgilerini eksiksiz doldurunuz.";
                return RedirectToAction(nameof(Detay), new { id = model.EvcilHayvanId });
            }

            var sonuc = await _hayvanService.AsiKaydiEkleAsync(model, AktifKullaniciId());
            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Detay), new { id = model.EvcilHayvanId });
        }

        [HttpGet]
        public async Task<IActionResult> AsiDuzenle(int id)
        {
            var model = await _hayvanService.AsiBeyaniDuzenleModeliGetirAsync(id, AktifKullaniciId());
            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AsiDuzenle(AsiBeyaniDuzenleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var sonuc = await _hayvanService.AsiBeyaniGuncelleAsync(model, AktifKullaniciId());
            if (!sonuc.Basarili)
            {
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
                return View(model);
            }

            TempData["Basari"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Detay), new { id = model.EvcilHayvanId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AsiSil(int id, int hayvanId)
        {
            var sonuc = await _hayvanService.AsiKaydiSilAsync(id, AktifKullaniciId());
            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Detay), new { id = hayvanId });
        }
    }
}