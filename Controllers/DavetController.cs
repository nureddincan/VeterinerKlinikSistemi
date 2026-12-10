using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Controllers
{
    // Hekim davet bağlantısının açıldığı sayfa
    public class DavetController : Controller
    {
        private readonly IKlinikYonetimService _klinikService;
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public DavetController(
            IKlinikYonetimService klinikService,
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager)
        {
            _klinikService = klinikService;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        public async Task<IActionResult> Kabul(string token)
        {
            var davet = await _klinikService.DavetDetayGetirAsync(token);
            if (davet == null)
            {
                TempData["Hata"] = "Davet bağlantısı geçersiz veya süresi dolmuş.";
                return RedirectToAction("Index", "Home");
            }

            // Davet yalnızca davet edilen e-posta ile kabul edilebilir
            if (User.Identity?.IsAuthenticated == true)
            {
                var kullanici = await _userManager.GetUserAsync(User);
                ViewBag.GirisYapanEmail = kullanici?.Email;
                ViewBag.EmailEslesiyorMu = string.Equals(
                    kullanici?.Email?.Trim(),
                    davet.DavetEdilenEmail.Trim(),
                    StringComparison.OrdinalIgnoreCase);
            }

            return View(davet);
        }

        // Daveti kabul eder
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Onayla(string token)
        {
            var kullanici = await _userManager.GetUserAsync(User);
            if (kullanici == null)
            {
                return RedirectToAction("GirisYap", "Hesap");
            }

            var sonuc = await _klinikService.DavetKabulEtAsync(token, kullanici.Id);
            if (!sonuc.Basarili)
            {
                TempData["Hata"] = sonuc.Mesaj;
                return RedirectToAction(nameof(Kabul), new { token });
            }

            // Yeni rolün hemen geçerli olması için oturum yenilenir
            await _signInManager.RefreshSignInAsync(kullanici);

            TempData["Basari"] = sonuc.Mesaj;
            return RedirectToAction("Index", "VeterinerPanel");
        }
    }
}