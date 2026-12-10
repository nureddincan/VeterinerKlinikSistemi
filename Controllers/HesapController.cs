using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinikSistemi.Mcp;
using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Models.ViewModels;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Controllers
{
    public class HesapController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IKlinikYonetimService _klinikService;

        public HesapController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            IKlinikYonetimService klinikService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _klinikService = klinikService;
        }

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

            var sonuc = await _userManager.CreateAsync(yeniKullanici, model.Parola);

            if (sonuc.Succeeded)
            {
                await _userManager.AddToRoleAsync(yeniKullanici, "Uye");

                // Eğer kayıt işlemi bir klinik daveti üzerinden yapılıyorsa daveti otomatik kabul et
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

            foreach (var hata in sonuc.Errors)
            {
                ModelState.AddModelError(string.Empty, hata.Description);
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult GirisYap(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl; // ViewData["ReturnUrl"] = returnUrl; satırı, yönlendirme URL'sini (returnUrl) ViewData sözlüğüne ekler. Bu, kullanıcı giriş yaptıktan sonra yönlendirileceği sayfanın URL'sini saklamak için kullanılır. Eğer returnUrl null ise, kullanıcı giriş yaptıktan sonra varsayılan olarak ana sayfaya yönlendirilir. ViewData, ASP.NET Core MVC'de controller ile view arasında veri taşımak için kullanılan bir yapıdır. ViewData, bir sözlük (dictionary) yapısına sahiptir ve key-value (anahtar-değer) çiftleri şeklinde veri saklar. Controller tarafında veriler ViewData'ya eklenir ve view tarafında bu verilere erişilir. Örneğin, controller'da ViewData["ReturnUrl"] = returnUrl; şeklinde bir değer eklenirse, view tarafında @ViewData["ReturnUrl"] ifadesi ile bu değere erişilebilir. Bu yapı, controller ile view arasında geçici veri taşımak için kullanılır ve genellikle yönlendirme URL'leri, mesajlar veya diğer geçici veriler için tercih edilir.
            return View();
        }

        [HttpPost] // [HttpPost] özniteliği, bir eylem yönteminin (action method) yalnızca HTTP POST istekleri için kullanılacağını belirtir. Bu, form gönderimleri veya veri oluşturma işlemleri gibi durumlarda kullanılır. HTTP POST, sunucuya veri göndermek için kullanılan bir HTTP yöntemidir ve genellikle veri oluşturma veya güncelleme işlemlerinde tercih edilir. Bu öznitelik, eylem yönteminin yalnızca POST isteklerine yanıt vereceğini ve GET istekleri için kullanılmayacağını belirtir.
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GirisYap(GirisViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var sonuc = await _signInManager.PasswordSignInAsync(
                model.Email,
                model.Parola,
                model.BeniHatirla,
                lockoutOnFailure: false);

            if (sonuc.Succeeded)
            {
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, "E-posta adresi veya parola hatalı.");
            return View(model);
        }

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
        // Üyenin, yapay zekâ asistanını (MCP) hesabına bağlamak için kullandığı kişisel anahtar sayfası
        [Authorize(Roles = "Uye")]
        [HttpGet]
        public async Task<IActionResult> McpAnahtari()
        {
            var kullanici = await _userManager.GetUserAsync(User);
            ViewBag.AnahtarVarMi = await _userManager.GetAuthenticationTokenAsync(
                kullanici!, McpAnahtarDogrulama.Saglayici, McpAnahtarDogrulama.TokenAdi) != null;
            return View();
        }

        [Authorize(Roles = "Uye")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> McpAnahtariOlustur()
        {
            var kullanici = await _userManager.GetUserAsync(User);
            var anahtar = McpAnahtarDogrulama.AnahtarUret();

            // Yalnızca özet kaydedilir; yeni anahtar oluşturulunca eskisi geçersiz olur
            await _userManager.SetAuthenticationTokenAsync(
                kullanici!, McpAnahtarDogrulama.Saglayici, McpAnahtarDogrulama.TokenAdi,
                McpAnahtarDogrulama.Ozet(anahtar));

            ViewBag.AnahtarVarMi = true;
            return View("McpAnahtari", anahtar); // Anahtar yalnızca bu sayfada, bir kez gösterilir
        }
    }
}