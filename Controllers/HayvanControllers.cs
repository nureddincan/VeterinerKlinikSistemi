using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Models.ViewModels;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Controllers
{
    [Authorize(Roles = "Uye")]
    public class HayvanController : Controller
    {
        private readonly IHayvanService _hayvanService; // HayvanService'i kullanmak için bir alan tanımlıyoruz
        private readonly UserManager<AppUser> _userManager; // UserManager'ı kullanmak için bir alan tanımlıyoruz

        public HayvanController(IHayvanService hayvanService, UserManager<AppUser> userManager) // Constructor ile bağımlılıkları alıyoruz.
        {
            _hayvanService = hayvanService;
            _userManager = userManager;
        }

        private string AktifKullaniciId() => _userManager.GetUserId(User)!; // Aktif kullanıcının ID'sini almak için bir yardımcı metot. Nasıl çalışır?: Kullanıcı oturum açmışsa, User nesnesi üzerinden kullanıcı ID'sini alır. Eğer kullanıcı oturum açmamışsa, null döner. User nereden geliyor?: User, Controller sınıfının bir özelliğidir ve oturum açmış kullanıcının bilgilerini içerir. Bu metot, aktif kullanıcının ID'sini almak için User nesnesini kullanır.

        // Hayvanlarım Listesi
        public async Task<IActionResult> Index()
        {
            var hayvanlar = await _hayvanService.KullanicininHayvanlariniGetirAsync(AktifKullaniciId());
            return View(hayvanlar);
        }

        // Hayvan Detayı ve Aşı Takvimi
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            var sonuc = await _hayvanService.HayvanSilAsync(id, AktifKullaniciId());
            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Index));
        }

        // ==================== AŞI TAKVİMİ İŞLEMLERİ ====================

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
            // IDOR Koruması: Servis yalnızca kullanıcının kendi "Sahip Beyanı" kaydını döndürür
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