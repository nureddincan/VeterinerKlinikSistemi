using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinikSistemi.Mcp;
using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Models.ViewModels;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Controllers
{
    // Kayıt, giriş, çıkış ve MCP anahtarı işlemleri
    public class HesapController : Controller
    {
        // UserManager kullanıcı işlemleri, SignInManager oturum işlemleri için
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IKlinikYonetimService _klinikService;

        // Bağımlılıklar constructor'dan gelir (Dependency Injection)
        public HesapController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            IKlinikYonetimService klinikService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _klinikService = klinikService;
        }

        // Davet bağlantısıyla gelindiyse e-posta formda hazır gelir
        [HttpGet]
        public async Task<IActionResult> KayitOl(string? davetToken = null)
        {
            var model = new KayitViewModel();

            if (!string.IsNullOrWhiteSpace(davetToken))
            {
                var davet = await _klinikService.DavetDetayGetirAsync(davetToken);
                if (davet != null)
                {
                    model.DavetToken = davet.Token;
                    model.Email = davet.DavetEdilenEmail;
                    ViewBag.DavetKlinikAdi = davet.KlinikAdi;
                }
                else
                {
                    TempData["Hata"] = "Davet bağlantısı geçersiz veya süresi dolmuş. Standart üye kaydı oluşturabilirsiniz.";
                }
            }

            return View(model);
        }

        // AntiForgery: formun gerçekten bu siteden gönderildiğini doğrular (CSRF koruması)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KayitOl(KayitViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var yeniKullanici = new AppUser
            {
                UserName = model.Email.Trim(),
                Email = model.Email.Trim(),
                Ad = model.Ad.Trim(),
                Soyad = model.Soyad.Trim(),
                PhoneNumber = model.Telefon.Trim(),
                EmailConfirmed = true
            };

            // Parola hash'lenerek kaydedilir
            var sonuc = await _userManager.CreateAsync(yeniKullanici, model.Parola);

            if (sonuc.Succeeded)
            {
                // Kayıt olan herkes "Uye" rolü alır
                await _userManager.AddToRoleAsync(yeniKullanici, "Uye");

                // Davetle kayıt olduysa davet de kabul edilir
                if (!string.IsNullOrWhiteSpace(model.DavetToken))
                {
                    var davetSonuc = await _klinikService.DavetKabulEtAsync(model.DavetToken, yeniKullanici.Id);
                    await _signInManager.SignInAsync(yeniKullanici, isPersistent: false);

                    if (davetSonuc.Basarili)
                    {
                        TempData["Basari"] = davetSonuc.Mesaj;
                        return RedirectToAction("Index", "VeterinerPanel");
                    }

                    TempData["Hata"] = davetSonuc.Mesaj;
                    return RedirectToAction("Index", "Home");
                }

                await _signInManager.SignInAsync(yeniKullanici, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }

            // Identity hataları formda gösterilir
            foreach (var hata in sonuc.Errors)
            {
                ModelState.AddModelError(string.Empty, hata.Description);
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult GirisYap(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GirisYap(GirisViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Doğruysa oturum çerezi oluşturulur
            var sonuc = await _signInManager.PasswordSignInAsync(
                model.Email,
                model.Parola,
                model.BeniHatirla,
                lockoutOnFailure: false);

            if (sonuc.Succeeded)
            {
                // IsLocalUrl: başka bir siteye yönlendirmeyi engeller
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, "E-posta adresi veya parola hatalı.");
            return View(model);
        }

        // Çıkış POST ile yapılır ki bir bağlantıyla tetiklenemesin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CikisYap()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult ErisimEngellendi()
        {
            return View();
        }
        // Üyenin MCP anahtarı sayfası
        [Authorize(Roles = "Uye")]
        [HttpGet]
        public async Task<IActionResult> McpAnahtari()
        {
            var kullanici = await _userManager.GetUserAsync(User);
            ViewBag.AnahtarVarMi = await _userManager.GetAuthenticationTokenAsync(
                kullanici!, McpAnahtarDogrulama.Saglayici, McpAnahtarDogrulama.TokenAdi) != null;
            return View();
        }

        // Yeni anahtar üretir, eskisi geçersiz olur. Sayfa önbelleğe alınmaz
        [Authorize(Roles = "Uye")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> McpAnahtariOlustur()
        {
            var kullanici = await _userManager.GetUserAsync(User);
            var anahtar = McpAnahtarDogrulama.AnahtarUret();

            // Anahtarın kendisi değil özeti (hash) saklanır
            await _userManager.SetAuthenticationTokenAsync(
                kullanici!, McpAnahtarDogrulama.Saglayici, McpAnahtarDogrulama.TokenAdi,
                McpAnahtarDogrulama.Ozet(anahtar));

            ViewBag.AnahtarVarMi = true;
            return View("McpAnahtari", anahtar);
        }
    }
}