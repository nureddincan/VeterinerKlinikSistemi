using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Models.ViewModels;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Controllers
{
    // Veteriner paneli. Klinik ayarları ayrıca klinik sahibi olmayı gerektirir
    [Authorize(Roles = "Veteriner")]
    public class VeterinerPanelController : Controller
    {
        private readonly IRandevuService _randevuService;
        private readonly IKlinikYonetimService _klinikService;
        private readonly UserManager<AppUser> _userManager;

        public VeterinerPanelController(
            IRandevuService randevuService,
            IKlinikYonetimService klinikService,
            UserManager<AppUser> userManager)
        {
            _randevuService = randevuService;
            _klinikService = klinikService;
            _userManager = userManager;
        }

        // Giriş yapan hekimin Id'si
        private string AktifKullaniciId() => _userManager.GetUserId(User)!;


        // Hekimin randevuları, duruma göre filtrelenebilir
        [HttpGet]
        public async Task<IActionResult> Index(RandevuDurumu? durum = null)
        {
            var userId = AktifKullaniciId();
            var sahipBilgi = await _randevuService.KlinikSahibiBilgisiGetirAsync(userId);
            ViewBag.KlinikSahibiMi = sahipBilgi.KlinikSahibiMi;
            ViewBag.KlinikAdi = sahipBilgi.Klinik?.Ad;

            var tumRandevular = await _randevuService.HekiminRandevulariniGetirAsync(userId);

            ViewBag.SeciliDurum = durum;
            ViewBag.ToplamSayi = tumRandevular.Count;
            ViewBag.BekleyenSayi = tumRandevular.Count(r => r.Durum == RandevuDurumu.Bekliyor);
            ViewBag.OnayliSayi = tumRandevular.Count(r => r.Durum == RandevuDurumu.Onaylandi);
            ViewBag.TamamlananSayi = tumRandevular.Count(r => r.Durum == RandevuDurumu.Tamamlandi);

            var filtrelenmis = durum.HasValue
                ? tumRandevular.Where(r => r.Durum == durum.Value).ToList()
                : tumRandevular;

            return View(filtrelenmis);
        }

        [HttpGet]
        public async Task<IActionResult> Detay(int id)
        {
            var detay = await _randevuService.HekimRandevuDetayGetirAsync(id, AktifKullaniciId());
            if (detay == null)
            {
                TempData["Hata"] = "Randevu bulunamadı veya bu randevuyu görüntüleme yetkiniz yok.";
                return RedirectToAction(nameof(Index));
            }

            return View(detay);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        // Bekleyen randevuyu onaylar veya reddeder
        public async Task<IActionResult> Onayla(int id)
        {
            var sonuc = await _randevuService.RandevuDurumGuncelleAsync(
                id, AktifKullaniciId(), RandevuDurumu.Onaylandi);

            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reddet(int id)
        {
            var sonuc = await _randevuService.RandevuDurumGuncelleAsync(
                id, AktifKullaniciId(), RandevuDurumu.Reddedildi);

            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        // Muayene notu yazılıp randevu tamamlanır
        public async Task<IActionResult> MuayeneTamamla(int randevuId, string? muayeneNotu)
        {
            var sonuc = await _randevuService.MuayeneTamamlaAsync(
                randevuId, AktifKullaniciId(), muayeneNotu);

            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Detay), new { id = randevuId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        // Muayene sırasında aşı kaydı
        public async Task<IActionResult> AsiEkle(
    int randevuId,
    [Bind(Prefix = "YeniAsiFormu")] AsiKaydiEkleViewModel asiModel)
        {
            var kullaniciId = AktifKullaniciId();

            if (!ModelState.IsValid)
            {
                var detay = await _randevuService.HekimRandevuDetayGetirAsync(
                    randevuId, kullaniciId);

                if (detay == null)
                {
                    TempData["Hata"] = "Randevu bulunamadı veya bu randevuyu görüntüleme yetkiniz yok.";
                    return RedirectToAction(nameof(Index));
                }

                detay.YeniAsiFormu = asiModel;
                return View(nameof(Detay), detay);
            }

            var sonuc = await _randevuService.HekimRandevudanAsiEkleAsync(
                randevuId, kullaniciId, asiModel);

            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Detay), new { id = randevuId });
        }

        [HttpGet]
        public async Task<IActionResult> AsiDuzenle(int randevuId, int asiId)
        {
            var model = await _randevuService.HekimAsiDuzenleModeliGetirAsync(randevuId, asiId, AktifKullaniciId());
            if (model == null)
            {
                TempData["Hata"] = "Aşı kaydı bulunamadı veya bu kaydı düzenleme yetkiniz yok.";
                return RedirectToAction(nameof(Detay), new { id = randevuId });
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AsiDuzenle(AsiKaydiDuzenleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var sonuc = await _randevuService.HekimRandevudanAsiGuncelleAsync(model, AktifKullaniciId());
            if (!sonuc.Basarili)
            {
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
                return View(model);
            }

            TempData["Basari"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Detay), new { id = model.RandevuId });
        }


        // Klinik sahibi değilse erişim engellenir
        [HttpGet]
        public async Task<IActionResult> KlinikAyarlari()
        {
            var (klinikSahibiMi, _, klinik) = await _randevuService.KlinikSahibiBilgisiGetirAsync(AktifKullaniciId());
            if (!klinikSahibiMi || klinik == null)
            {
                return Forbid();
            }

            var model = new KlinikSahibiAyarlarViewModel
            {
                Klinik = klinik,
                SahipUserId = AktifKullaniciId(),
                Hizmetler = await _klinikService.TumHizmetleriGetirAsync(klinik.Id),
                Hekimler = await _klinikService.TumVeterinerleriGetirAsync(klinik.Id),
                BekleyenDavetler = await _klinikService.KliniginBekleyenDavetleriniGetirAsync(klinik.Id)
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KlinikBilgiGuncelle(Klinik klinik)
        {
            var sahipBilgi = await _randevuService.KlinikSahibiBilgisiGetirAsync(AktifKullaniciId());
            if (!sahipBilgi.KlinikSahibiMi || sahipBilgi.Klinik == null)
            {
                TempData["Hata"] = "Yetkisiz işlem.";
                return RedirectToAction(nameof(Index));
            }

            if(ModelState.IsValid == false)
            {
                TempData["Hata"] = "Lütfen tüm alanları doğru şekilde doldurun.";
                return RedirectToAction(nameof(KlinikAyarlari));
            }

            // Formdan gelen Id'ye güvenilmez, sahibin kendi kliniği yazılır
            klinik.Id = sahipBilgi.Klinik.Id;
            var sonuc = await _klinikService.KlinikGuncelleAsync(klinik);

            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(KlinikAyarlari));
        }


        // Klinik sahibinin hizmet işlemleri
        [HttpGet]
        public async Task<IActionResult> HizmetEkle()
        {
            var sahipBilgi = await _randevuService.KlinikSahibiBilgisiGetirAsync(AktifKullaniciId());
            if (!sahipBilgi.KlinikSahibiMi || sahipBilgi.Klinik == null)
            {
                TempData["Hata"] = "Yetkisiz işlem.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.KlinikAdi = sahipBilgi.Klinik.Ad;
            return View("HizmetForm", new Hizmet { SureDakika = 30 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HizmetEkle(Hizmet hizmet)
        {
            var sahipBilgi = await _randevuService.KlinikSahibiBilgisiGetirAsync(AktifKullaniciId());
            if (!sahipBilgi.KlinikSahibiMi || sahipBilgi.Klinik == null)
            {
                TempData["Hata"] = "Yetkisiz işlem.";
                return RedirectToAction(nameof(Index));
            }

            // KlinikId formdan değil oturumdaki sahipten alınır
            hizmet.KlinikId = sahipBilgi.Klinik.Id;
            if (!ModelState.IsValid)
            {
                ViewBag.KlinikAdi = sahipBilgi.Klinik.Ad;
                return View("HizmetForm", hizmet);
            }

            var sonuc = await _klinikService.HizmetEkleAsync(hizmet);
            if (!sonuc.Basarili)
            {
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
                ViewBag.KlinikAdi = sahipBilgi.Klinik.Ad;
                return View("HizmetForm", hizmet);
            }

            TempData["Basari"] = sonuc.Mesaj;
            return RedirectToAction(nameof(KlinikAyarlari));
        }

        [HttpGet]
        public async Task<IActionResult> HizmetDuzenle(int id)
        {
            var sahipBilgi = await _randevuService.KlinikSahibiBilgisiGetirAsync(AktifKullaniciId());
            if (!sahipBilgi.KlinikSahibiMi || sahipBilgi.Klinik == null)
            {
                TempData["Hata"] = "Yetkisiz işlem.";
                return RedirectToAction(nameof(Index));
            }

            var hizmet = await _klinikService.HizmetGetirAsync(id);
            // Başka kliniğin hizmeti düzenlenemez
            if (hizmet == null || hizmet.KlinikId != sahipBilgi.Klinik.Id)
            {
                TempData["Hata"] = "Hizmet bulunamadı veya bu işlem için yetkiniz yok.";
                return RedirectToAction(nameof(KlinikAyarlari));
            }

            ViewBag.KlinikAdi = sahipBilgi.Klinik.Ad;
            return View("HizmetForm", hizmet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HizmetDuzenle(Hizmet hizmet)
        {
            var sahipBilgi = await _randevuService.KlinikSahibiBilgisiGetirAsync(AktifKullaniciId());
            if (!sahipBilgi.KlinikSahibiMi || sahipBilgi.Klinik == null)
            {
                TempData["Hata"] = "Yetkisiz işlem.";
                return RedirectToAction(nameof(Index));
            }

            var mevcut = await _klinikService.HizmetGetirAsync(hizmet.Id);
            if (mevcut == null || mevcut.KlinikId != sahipBilgi.Klinik.Id)
            {
                TempData["Hata"] = "Hizmet bulunamadı veya bu işlem için yetkiniz yok.";
                return RedirectToAction(nameof(KlinikAyarlari));
            }

            hizmet.KlinikId = sahipBilgi.Klinik.Id;
            if (!ModelState.IsValid)
            {
                ViewBag.KlinikAdi = sahipBilgi.Klinik.Ad;
                return View("HizmetForm", hizmet);
            }

            var sonuc = await _klinikService.HizmetGuncelleAsync(hizmet);
            if (!sonuc.Basarili)
            {
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
                ViewBag.KlinikAdi = sahipBilgi.Klinik.Ad;
                return View("HizmetForm", hizmet);
            }

            TempData["Basari"] = sonuc.Mesaj;
            return RedirectToAction(nameof(KlinikAyarlari));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HizmetSil(int id)
        {
            var sahipBilgi = await _randevuService.KlinikSahibiBilgisiGetirAsync(AktifKullaniciId());
            if (!sahipBilgi.KlinikSahibiMi || sahipBilgi.Klinik == null)
            {
                TempData["Hata"] = "Yetkisiz işlem.";
                return RedirectToAction(nameof(Index));
            }

            var hizmet = await _klinikService.HizmetGetirAsync(id);
            if (hizmet == null || hizmet.KlinikId != sahipBilgi.Klinik.Id)
            {
                TempData["Hata"] = "Hizmet bulunamadı veya bu işlem için yetkiniz yok.";
                return RedirectToAction(nameof(KlinikAyarlari));
            }

            var sonuc = await _klinikService.HizmetSilAsync(id);
            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(KlinikAyarlari));
        }


        // Yeni hekim doğrudan eklenmez, davet gönderilir
        [HttpGet]
        public async Task<IActionResult> HekimEkle()
        {
            var (klinikSahibiMi, _, klinik) = await _randevuService.KlinikSahibiBilgisiGetirAsync(AktifKullaniciId());
            if (!klinikSahibiMi || klinik == null)
            {
                return Forbid();
            }

            ViewBag.KlinikAdi = klinik.Ad;
            ViewBag.KlinikHizmetleri = await _klinikService.TumHizmetleriGetirAsync(klinik.Id);
            return View(new KlinikDavetOlusturViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HekimEkle(KlinikDavetOlusturViewModel model)
        {
            var (klinikSahibiMi, _, klinik) = await _randevuService.KlinikSahibiBilgisiGetirAsync(AktifKullaniciId());
            if (!klinikSahibiMi || klinik == null)
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.KlinikAdi = klinik.Ad;
                ViewBag.KlinikHizmetleri = await _klinikService.TumHizmetleriGetirAsync(klinik.Id);
                return View(model);
            }

            var sonuc = await _klinikService.KlinikDavetOlusturAsync(klinik.Id, AktifKullaniciId(), model);
            if (!sonuc.Basarili)
            {
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
                ViewBag.KlinikAdi = klinik.Ad;
                ViewBag.KlinikHizmetleri = await _klinikService.TumHizmetleriGetirAsync(klinik.Id);
                return View(model);
            }

            TempData["Basari"] = sonuc.Mesaj;
            TempData["SonDavetLinki"] = Url.Action("Kabul", "Davet", new { token = sonuc.Token }, Request.Scheme);
            return RedirectToAction(nameof(KlinikAyarlari));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        // Bekleyen daveti iptal eder
        public async Task<IActionResult> DavetIptal(int id)
        {
            var (klinikSahibiMi, _, klinik) = await _randevuService.KlinikSahibiBilgisiGetirAsync(AktifKullaniciId());
            if (!klinikSahibiMi || klinik == null)
            {
                return Forbid();
            }

            var sonuc = await _klinikService.KlinikDavetIptalEtAsync(id, klinik.Id);
            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(KlinikAyarlari));
        }

        // Kendi kliniğindeki hekimin bilgilerini düzenler
        [HttpGet]
        public async Task<IActionResult> HekimDuzenle(int id)
        {
            var sahipBilgi = await _randevuService.KlinikSahibiBilgisiGetirAsync(AktifKullaniciId());
            if (!sahipBilgi.KlinikSahibiMi || sahipBilgi.Klinik == null)
            {
                TempData["Hata"] = "Yetkisiz işlem.";
                return RedirectToAction(nameof(Index));
            }

            var hekim = await _klinikService.VeterinerGetirAsync(id);
            if (hekim == null || hekim.KlinikId != sahipBilgi.Klinik.Id)
            {
                TempData["Hata"] = "Hekim bulunamadı veya bu işlem için yetkiniz yok.";
                return RedirectToAction(nameof(KlinikAyarlari));
            }

            // Haftalık program kayıtlı saatlerle doldurulur
            var haftalikProgram = VeterinerOlusturViewModel.VarsayilanHaftalikProgram();
            foreach (var gunItem in haftalikProgram)
            {
                var kayitli = hekim.MusaitlikSaatleri.FirstOrDefault(m => m.Gun == gunItem.Gun);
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
                Id = hekim.Id,
                Ad = hekim.Ad,
                Soyad = hekim.Soyad,
                UzmanlikAlani = hekim.UzmanlikAlani,
                KlinikId = sahipBilgi.Klinik.Id,
                SeciliHizmetIdler = hekim.VerebildigiHizmetler.Select(h => h.Id).ToList(),
                CalismaSaatleri = haftalikProgram
            };

            ViewBag.Klinik = sahipBilgi.Klinik;
            ViewBag.HekimEmail = hekim.AppUser?.Email;
            ViewBag.KlinikHizmetleri = await _klinikService.TumHizmetleriGetirAsync(sahipBilgi.Klinik.Id);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HekimDuzenle(VeterinerDuzenleViewModel model)
        {
            var sahipBilgi = await _randevuService.KlinikSahibiBilgisiGetirAsync(AktifKullaniciId());
            if (!sahipBilgi.KlinikSahibiMi || sahipBilgi.Klinik == null)
            {
                TempData["Hata"] = "Yetkisiz işlem.";
                return RedirectToAction(nameof(Index));
            }

            var mevcutHekim = await _klinikService.VeterinerGetirAsync(model.Id);
            if (mevcutHekim == null || mevcutHekim.KlinikId != sahipBilgi.Klinik.Id)
            {
                TempData["Hata"] = "Hekim bulunamadı veya bu işlem için yetkiniz yok.";
                return RedirectToAction(nameof(KlinikAyarlari));
            }

            // Hekim başka kliniğe taşınamasın
            model.KlinikId = sahipBilgi.Klinik.Id;

            if (!ModelState.IsValid)
            {
                ViewBag.Klinik = sahipBilgi.Klinik;
                ViewBag.HekimEmail = mevcutHekim.AppUser?.Email;
                ViewBag.KlinikHizmetleri = await _klinikService.TumHizmetleriGetirAsync(sahipBilgi.Klinik.Id);
                return View(model);
            }

            var sonuc = await _klinikService.VeterinerGuncelleAsync(model);
            if (!sonuc.Basarili)
            {
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
                ViewBag.Klinik = sahipBilgi.Klinik;
                ViewBag.HekimEmail = mevcutHekim.AppUser?.Email;
                ViewBag.KlinikHizmetleri = await _klinikService.TumHizmetleriGetirAsync(sahipBilgi.Klinik.Id);
                return View(model);
            }

            TempData["Basari"] = sonuc.Mesaj;
            return RedirectToAction(nameof(KlinikAyarlari));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HekimSil(int id)
        {
            var sahipBilgi = await _randevuService.KlinikSahibiBilgisiGetirAsync(AktifKullaniciId());
            if (!sahipBilgi.KlinikSahibiMi || sahipBilgi.Klinik == null)
            {
                TempData["Hata"] = "Yetkisiz işlem.";
                return RedirectToAction(nameof(Index));
            }

            var hekim = await _klinikService.VeterinerGetirAsync(id);
            if (hekim == null || hekim.KlinikId != sahipBilgi.Klinik.Id)
            {
                TempData["Hata"] = "Hekim bulunamadı veya bu işlem için yetkiniz yok.";
                return RedirectToAction(nameof(KlinikAyarlari));
            }

            // Klinik sahibi kendini silemez
            if (hekim.AppUserId == AktifKullaniciId())
            {
                TempData["Hata"] = "Klinik sahibi kendi kaydını silemez.";
                return RedirectToAction(nameof(KlinikAyarlari));
            }

            var sonuc = await _klinikService.VeterinerSilAsync(id);
            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(KlinikAyarlari));
        }
    }
}