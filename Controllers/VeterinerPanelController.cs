using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Models.ViewModels;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Controllers
{
    [Authorize(Roles = "Veteriner")]
    public class VeterinerPanelController : Controller
    {
        private readonly IRandevuService _randevuService;
        private readonly UserManager<AppUser> _userManager;

        public VeterinerPanelController(IRandevuService randevuService, UserManager<AppUser> userManager)
        {
            _randevuService = randevuService;
            _userManager = userManager;
        }

        private string AktifKullaniciId() => _userManager.GetUserId(User)!;

        // Hekimin Randevu Listesi ve Durum Filtresi
        [HttpGet]
        public async Task<IActionResult> Index(RandevuDurumu? durum = null)
        {
            var tumRandevular = await _randevuService.HekiminRandevulariniGetirAsync(AktifKullaniciId());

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

        // Randevu Detayı, Muayene Notu ve Klinik Onaylı Aşı Kaydı Ekranı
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
        public async Task<IActionResult> MuayeneTamamla(int randevuId, string? muayeneNotu)
        {
            var sonuc = await _randevuService.MuayeneTamamlaAsync(
                randevuId, AktifKullaniciId(), muayeneNotu);

            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Detay), new { id = randevuId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AsiEkle(int randevuId, [Bind(Prefix = "YeniAsiFormu")] AsiKaydiEkleViewModel asiModel)
        {
            if (string.IsNullOrWhiteSpace(asiModel.AsiAdi))
            {
                TempData["Hata"] = "Aşı adı alanı zorunludur.";
                return RedirectToAction(nameof(Detay), new { id = randevuId });
            }

            var sonuc = await _randevuService.HekimRandevudanAsiEkleAsync(
                randevuId, AktifKullaniciId(), asiModel);

            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Detay), new { id = randevuId });
        }
    }
}