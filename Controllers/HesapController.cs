using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Models.ViewModels;

namespace VeterinerKlinikSistemi.Controllers
{
    public class HesapController : Controller
    {
        private readonly UserManager<AppUser> _userManager; // UserManager<AppUser> türünde bir alan, kullanıcı yönetimi işlemlerini gerçekleştirmek için kullanılan ASP.NET Core Identity'nin bir parçasıdır. Bu, kullanıcı oluşturma, silme, şifre yönetimi gibi işlemleri sağlar.
        private readonly SignInManager<AppUser> _signInManager; // SignInManager<AppUser> türünde bir alan, kullanıcı oturum açma ve oturum kapatma işlemlerini yönetmek için kullanılan ASP.NET Core Identity'nin bir parçasıdır. Bu, kullanıcıların sisteme giriş yapmasını ve kimliklerini doğrulamasını sağlar.

        public HesapController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager) // HesapController sınıfının yapıcı metodu, UserManager<AppUser> ve SignInManager<AppUser> türünde iki parametre alır. Bu parametreler, kullanıcı yönetimi ve oturum açma işlemlerini gerçekleştirmek için kullanılan ASP.NET Core Identity'nin bir parçasıdır. Bu parametreler, bağımlılık enjeksiyonu (Dependency Injection) yoluyla sağlanır ve sınıfın alanlarına atanır. 
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult KayitOl()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // [ValidateAntiForgeryToken] özniteliği, CSRF (Cross-Site Request Forgery) saldırılarına karşı koruma sağlar. Bu, form gönderimlerinde güvenliği artırmak için kullanılır ve yalnızca geçerli bir anti-forgery token ile yapılan isteklerin kabul edilmesini sağlar.
        public async Task<IActionResult> KayitOl(KayitViewModel model)
        {
            if (!ModelState.IsValid) // ModelState.IsValid, modelin doğrulama kurallarına uygun olup olmadığını kontrol eder. Eğer model geçerli değilse, kullanıcıya uygun hata mesajları gösterilir ve form tekrar görüntülenir.
            {
                return View(model);
            }

            // Yeni üye bilgilerini oluştur (Ad ve Soyad ayrı alanlarda tutulur)
            var yeniKullanici = new AppUser
            {
                UserName = model.Email,
                Email = model.Email,
                Ad = model.Ad.Trim(),
                Soyad = model.Soyad.Trim(),
                PhoneNumber = model.Telefon.Trim(),
                EmailConfirmed = true
            };

            var sonuc = await _userManager.CreateAsync(yeniKullanici, model.Parola); // _userManager.CreateAsync(yeniKullanici, model.Parola) çağrısı, yeni bir kullanıcı oluşturmak için kullanılır. Bu, kullanıcı bilgilerini veritabanına kaydeder ve şifreyi güvenli bir şekilde saklar. Asenkron olarak çalışır ve işlemin sonucunu döndürür.

            if (sonuc.Succeeded)
            {
                // Kayıt olan her hayvan sahibine varsayılan olarak "Uye" rolü atanır
                await _userManager.AddToRoleAsync(yeniKullanici, "Uye");
                await _signInManager.SignInAsync(yeniKullanici, isPersistent: false); // _signInManager.SignInAsync(yeniKullanici, isPersistent: false) çağrısı, yeni oluşturulan kullanıcıyı sisteme giriş yaptırmak için kullanılır. isPersistent: false parametresi, oturumun tarayıcı kapatıldığında sona ermesini sağlar. Bu, kullanıcıların sisteme giriş yaptıktan sonra oturumlarının geçici olmasını sağlar.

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
    }
}