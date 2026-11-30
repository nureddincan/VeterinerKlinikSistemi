using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Models.ViewModels;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Controllers
{
    [Authorize(Roles = "Admin")] // AdminController sınıfı, yalnızca "Admin" rolüne sahip kullanıcıların erişebileceği bir controller olduğunu belirtir. Bu, uygulamanın güvenliğini artırmak ve yalnızca yetkili kullanıcıların yönetim işlemlerini gerçekleştirmesini sağlamak için kullanılır.
    public class AdminController : Controller
    {
        private readonly IKlinikYonetimService _yonetimService; // IKlinikYonetimService türünde bir alan tanımlar. Bu alan, yönetim işlemleri için gerekli olan servis nesnesini tutar ve controller içinde kullanılabilir hale getirir.

        public AdminController(IKlinikYonetimService yonetimService) // AdminController sınıfının yapıcı metodu, IKlinikYonetimService türünde bir bağımlılığı alır ve _yonetimService alanına atar. Bu sayede controller içinde yönetim işlemleri için gerekli olan servis kullanılabilir hale gelir.
        {
            _yonetimService = yonetimService;
        }

        // Yönetim Paneli Özeti
        public async Task<IActionResult> Index()
        {
            var klinikler = await _yonetimService.TumKlinikleriGetirAsync();
            var hizmetler = await _yonetimService.TumHizmetleriGetirAsync();
            var veterinerler = await _yonetimService.TumVeterinerleriGetirAsync();

            ViewBag.KlinikSayisi = klinikler.Count; // Klinik sayısını ViewBag'e ekle
            ViewBag.HizmetSayisi = hizmetler.Count; // Hizmet sayısını ViewBag'e ekle
            ViewBag.VeterinerSayisi = veterinerler.Count; // Veteriner sayısını ViewBag'e ekle
            // ViewBag: ViewBag, ASP.NET Core MVC'de bir controller'dan view'e veri taşımak için kullanılan dinamik bir nesnedir. ViewBag, controller'da oluşturulan verileri view'e iletmek için kullanılır ve view içinde bu verilere erişim sağlar. ViewBag, dinamik bir yapıya sahip olduğu için herhangi bir türde veri taşıyabilir ve view içinde kolayca kullanılabilir. Örneğin, controller'da ViewBag.KlinikSayisi = klinikler.Count; şeklinde bir değer atandığında, view içinde @ViewBag.KlinikSayisi ifadesiyle bu değere erişilebilir.

            return View();
        }

        // ==================== KLİNİK YÖNETİMİ ====================

        public async Task<IActionResult> Klinikler()
        {
            var liste = await _yonetimService.TumKlinikleriGetirAsync();
            return View(liste);
        }

        [HttpGet]
        public IActionResult KlinikEkle()
        {
            return View(new Klinik());
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // CSRF (Cross-Site Request Forgery) saldırılarına karşı koruma sağlar. Bu öznitelik, form gönderimlerinde güvenliği artırmak için kullanılır. Form gönderildiğinde, sunucu tarafında doğrulama yapılır ve geçerli bir token ile eşleşmezse isteği reddeder. Bu sayede kötü niyetli kullanıcıların sahte istekler göndermesi engellenir.
        public async Task<IActionResult> KlinikEkle(Klinik model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var sonuc = await _yonetimService.KlinikEkleAsync(model);
            if (!sonuc.Basarili)
            {
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
                return View(model);
            }

            TempData["Basari"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Klinikler)); // RedirectToAction: RedirectToAction, ASP.NET Core MVC'de bir controller action'ına yönlendirme yapmak için kullanılan bir yöntemdir. Bu yöntem, belirtilen action'a yönlendirme yapar ve tarayıcıyı yeni bir URL'ye yönlendirir. Örneğin, return RedirectToAction(nameof(Klinikler)); ifadesi, "Klinikler" action'ına yönlendirme yapar ve kullanıcıyı bu action'ın view'ine yönlendirir. Neden nameof?: nameof operatörü, C# dilinde bir öğenin adını almak için kullanılan bir operatördür. Bu operatör, derleme zamanında öğenin adını alır ve string olarak döndürür. nameof kullanmanın avantajı, kodun daha güvenli ve bakımı kolay hale gelmesidir. Örneğin, action adını doğrudan string olarak yazmak yerine nameof kullanmak, action adının değişmesi durumunda derleyici hatası almanızı sağlar ve böylece hataları önler. Bu nedenle, RedirectToAction(nameof(Klinikler)) ifadesi, "Klinikler" action'ının adını güvenli bir şekilde alır ve yönlendirme yapar.
        }

        [HttpGet]
        public async Task<IActionResult> KlinikDuzenle(int id)
        {
            var klinik = await _yonetimService.KlinikGetirAsync(id);
            if (klinik == null)
            {
                return NotFound();
            }
            return View(klinik);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KlinikDuzenle(Klinik model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var sonuc = await _yonetimService.KlinikGuncelleAsync(model);
            if (!sonuc.Basarili)
            {
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
                return View(model);
            }

            TempData["Basari"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Klinikler));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KlinikSil(int id)
        {
            var sonuc = await _yonetimService.KlinikSilAsync(id);
            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Klinikler));
        }

        // ==================== HİZMET YÖNETİMİ ====================

        public async Task<IActionResult> Hizmetler()
        {
            var liste = await _yonetimService.TumHizmetleriGetirAsync();
            return View(liste);
        }

        [HttpGet]
        public async Task<IActionResult> HizmetEkle()
        {
            await KlinikleriDropdownDoldurAsync(); // KlinikleriDropdownDoldurAsync metodu, view'de kullanılacak kliniklerin dropdown listesini doldurur. Bu sayede kullanıcı, hizmet eklerken hangi klinik için hizmet ekleyeceğini seçebilir.
            return View(new Hizmet { SureDakika = 30 }); // Hizmet modelini view'e gönderir ve varsayılan olarak SureDakika özelliğini 30 olarak ayarlar. Bu sayede kullanıcı, hizmet eklerken süreyi değiştirebilir veya varsayılan değeri kullanabilir.   
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HizmetEkle(Hizmet model)
        {
            if (!ModelState.IsValid)
            {
                await KlinikleriDropdownDoldurAsync(model.KlinikId);
                return View(model); // ModelState: ModelState, ASP.NET Core MVC'de model doğrulama ve hata yönetimi için kullanılan bir özelliktir. ModelState, controller içinde modelin doğrulama durumunu ve doğrulama hatalarını tutar. ModelState.IsValid özelliği, modelin doğrulama kurallarına uygun olup olmadığını kontrol eder. Eğer model geçerli değilse (IsValid false ise), controller genellikle view'e geri döner ve kullanıcıya hataları gösterir. Bu sayede kullanıcı, hataları düzelterek formu tekrar gönderebilir.
            }

            var sonuc = await _yonetimService.HizmetEkleAsync(model);
            if (!sonuc.Basarili)
            {
                ModelState.AddModelError(string.Empty, sonuc.Mesaj); // ModelState.AddModelError: ModelState.AddModelError, ASP.NET Core MVC'de model doğrulama hatalarını eklemek için kullanılan bir yöntemdir. Bu yöntem, belirli bir alan veya genel bir hata mesajını ModelState'e ekler. Örneğin, ModelState.AddModelError(string.Empty, sonuc.Mesaj); ifadesi, genel bir hata mesajını ModelState'e ekler ve view içinde bu hatayı göstermek için kullanılabilir. Bu sayede kullanıcı, form gönderiminde oluşan hataları görebilir ve düzeltebilir.
                await KlinikleriDropdownDoldurAsync(model.KlinikId);
                return View(model);
            }

            TempData["Basari"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Hizmetler));
        }

        [HttpGet]
        public async Task<IActionResult> HizmetDuzenle(int id)
        {
            var hizmet = await _yonetimService.HizmetGetirAsync(id);
            if (hizmet == null)
            {
                return NotFound();
            }

            await KlinikleriDropdownDoldurAsync(hizmet.KlinikId);
            return View(hizmet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HizmetDuzenle(Hizmet model)
        {
            if (!ModelState.IsValid)
            {
                await KlinikleriDropdownDoldurAsync(model.KlinikId);
                return View(model);
            }

            var sonuc = await _yonetimService.HizmetGuncelleAsync(model);
            if (!sonuc.Basarili)
            {
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
                await KlinikleriDropdownDoldurAsync(model.KlinikId);
                return View(model);
            }

            TempData["Basari"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Hizmetler));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HizmetSil(int id)
        {
            var sonuc = await _yonetimService.HizmetSilAsync(id);
            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Hizmetler));
        }

        // ==================== VETERİNER HEKİM YÖNETİMİ ====================

        public async Task<IActionResult> Veterinerler()
        {
            var liste = await _yonetimService.TumVeterinerleriGetirAsync();
            return View(liste);
        }

        [HttpGet]
        public async Task<IActionResult> VeterinerEkle()
        {
            await VeterinerFormVerileriniDoldurAsync();
            return View(new VeterinerOlusturViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VeterinerEkle(VeterinerOlusturViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await VeterinerFormVerileriniDoldurAsync(model.KlinikId);
                return View(model);
            }

            var sonuc = await _yonetimService.VeterinerOlusturAsync(model);
            if (!sonuc.Basarili)
            {
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
                // AddModelError: ModelState.AddModelError, ASP.NET Core MVC'de model doğrulama hatalarını eklemek için kullanılan bir yöntemdir. Bu yöntem, belirli bir alan veya genel bir hata mesajını ModelState'e ekler. Örneğin, ModelState.AddModelError(string.Empty, sonuc.Mesaj); ifadesi, genel bir hata mesajını ModelState'e ekler ve view içinde bu hatayı göstermek için kullanılabilir. Bu sayede kullanıcı, form gönderiminde oluşan hataları görebilir ve düzeltebilir. Nasıl Kullanılır?: ModelState.AddModelError, genellikle form gönderimlerinde doğrulama hatalarını kullanıcıya göstermek için kullanılır. Örneğin, bir kullanıcı formu doldururken zorunlu alanları boş bırakırsa veya geçersiz bir değer girerse, controller bu hataları ModelState'e ekler ve view'e geri döner. View içinde @Html.ValidationSummary() veya @Html.ValidationMessageFor() gibi yardımcı yöntemler kullanılarak bu hatalar kullanıcıya gösterilir. Bu sayede kullanıcı, hataları düzelterek formu tekrar gönderebilir.
                await VeterinerFormVerileriniDoldurAsync(model.KlinikId);
                return View(model);
            }

            TempData["Basari"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Veterinerler));
        }

        [HttpGet]
        public async Task<IActionResult> VeterinerDuzenle(int id)
        {
            var vet = await _yonetimService.VeterinerGetirAsync(id);
            if (vet == null)
            {
                return NotFound();
            }

            var haftalikProgram = VeterinerOlusturViewModel.VarsayilanHaftalikProgram(); // Önce boş bir haftalık program hazırlanıyor: Pazartesi, Salı, Çarşamba gibi günler.
            foreach (var gunItem in haftalikProgram) // Sonra listedeki günlere tek tek bakılıyor.
            {
                var kayitli = vet.MusaitlikSaatleri.FirstOrDefault(m => m.Gun == gunItem.Gun); // Veteriner hekimin kayıtlı çalışma saatlerini kontrol eder. Eğer veterinerin o gün için kayıtlı bir çalışma saati varsa, gunItem nesnesinin CalisiyorMu özelliğini true olarak ayarlar ve BaslangicSaati ile BitisSaati değerlerini kayıttan alır. Eğer veterinerin o gün için kayıtlı bir çalışma saati yoksa, gunItem nesnesinin CalisiyorMu özelliğini false olarak ayarlar. Bu sayede view'de veterinerin haftalık çalışma programı doğru bir şekilde gösterilir.
                if (kayitli != null)
                {
                    gunItem.CalisiyorMu = true;
                    gunItem.BaslangicSaati = kayitli.BaslangicSaati;
                    gunItem.BitisSaati = kayitli.BitisSaati;
                }
                else
                {
                    gunItem.CalisiyorMu = false;
                }
            }

            var model = new VeterinerDuzenleViewModel
            {
                Id = vet.Id,
                Ad = vet.Ad,
                Soyad = vet.Soyad,
                UzmanlikAlani = vet.UzmanlikAlani,
                KlinikId = vet.KlinikId,
                SeciliHizmetIdler = vet.VerebildigiHizmetler.Select(h => h.Id).ToList(), // Veteriner hekimin verebildiği hizmetlerin Id'lerini alır ve SeciliHizmetIdler listesine ekler. Bu sayede view'de veterinerin hangi hizmetleri verebildiği doğru bir şekilde gösterilir.
                CalismaSaatleri = haftalikProgram
            };

            await VeterinerFormVerileriniDoldurAsync(vet.KlinikId); // VeterinerFormVerileriniDoldurAsync metodu, veteriner ekleme ve düzenleme formlarında kullanılacak kliniklerin dropdown listesini doldurur. Bu sayede kullanıcı, veteriner eklerken veya düzenlerken hangi klinik için veteriner ekleyeceğini seçebilir.
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VeterinerDuzenle(VeterinerDuzenleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await VeterinerFormVerileriniDoldurAsync(model.KlinikId); // VeterinerFormVerileriniDoldurAsync metodu, veteriner ekleme ve düzenleme formlarında kullanılacak kliniklerin dropdown listesini doldurur. Bu sayede kullanıcı, veteriner eklerken veya düzenlerken hangi klinik için veteriner ekleyeceğini seçebilir.
                return View(model);
            }

            var sonuc = await _yonetimService.VeterinerGuncelleAsync(model); // VeterinerGuncelleAsync metodu, veteriner hekim bilgilerini günceller ve işlem sonucunu döner. Bu metodun amacı, veteriner hekim bilgilerini veritabanında güncellemek ve işlemin başarılı olup olmadığını kontrol etmektir.
            if (!sonuc.Basarili)
            {
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
                await VeterinerFormVerileriniDoldurAsync(model.KlinikId);
                return View(model);
            }

            TempData["Basari"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Veterinerler));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VeterinerSil(int id)
        {
            // VeterinerSilAsync metodu, belirtilen id'ye sahip veteriner hekimin bilgilerini veritabanından siler ve işlem sonucunu döner. Bu metodun amacı, veteriner hekimin veritabanından kalıcı olarak silinmesidir.
            var sonuc = await _yonetimService.VeterinerSilAsync(id);
            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Veterinerler));
        }

        // Yardımcı Metotlar
        private async Task KlinikleriDropdownDoldurAsync(int? seciliKlinikId = null)
        {
            var klinikler = await _yonetimService.TumKlinikleriGetirAsync();
            ViewBag.Klinikler = new SelectList(klinikler, "Id", "Ad", seciliKlinikId); // SelectList: SelectList, ASP.NET Core MVC'de bir dropdown listesi oluşturmak için kullanılan bir sınıftır. Bu sınıf, bir koleksiyondan (örneğin, bir liste veya veritabanı sorgusu) alınan verileri kullanarak bir dropdown listesi oluşturur. SelectList, dropdown listesinde gösterilecek metin ve değerleri belirlemek için kullanılır. Örneğin, ViewBag.Klinikler = new SelectList(klinikler, "Id", "Ad", seciliKlinikId); ifadesi, klinikler listesinden Id değerlerini dropdown listesinde değer olarak ve Ad değerlerini metin olarak kullanır. Ayrıca, seciliKlinikId parametresi ile hangi klinik seçili olarak gösterileceği belirlenir.
        }

        private async Task VeterinerFormVerileriniDoldurAsync(int? seciliKlinikId = null)
        {
            await KlinikleriDropdownDoldurAsync(seciliKlinikId);
            ViewBag.TumHizmetler = await _yonetimService.TumHizmetleriGetirAsync(); // ViewBag.TumHizmetler: ViewBag.TumHizmetler, ASP.NET Core MVC'de bir controller'dan view'e veri taşımak için kullanılan dinamik bir nesnedir. Bu özel ViewBag özelliği, tüm hizmetleri içeren bir listeyi view'e iletmek için kullanılır. ViewBag.TumHizmetler, view içinde @ViewBag.TumHizmetler ifadesiyle erişilebilir ve view içinde bu hizmetlerin listesi kullanılabilir. Bu sayede kullanıcı, veteriner hekim eklerken veya düzenlerken hangi hizmetleri verebileceğini seçebilir.
        }
    }
}