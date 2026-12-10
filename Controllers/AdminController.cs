using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Models.ViewModels;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Controllers
{
    // Admin paneli: klinik, hizmet ve veteriner CRUD işlemleri
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IKlinikYonetimService _yonetimService;

        public AdminController(IKlinikYonetimService yonetimService)
        {
            _yonetimService = yonetimService;
        }

        public async Task<IActionResult> Index()
        {
            var klinikler = await _yonetimService.TumKlinikleriGetirAsync();
            var hizmetler = await _yonetimService.TumHizmetleriGetirAsync();
            var veterinerler = await _yonetimService.TumVeterinerleriGetirAsync();

            ViewBag.KlinikSayisi = klinikler.Count;
            ViewBag.HizmetSayisi = hizmetler.Count;
            ViewBag.VeterinerSayisi = veterinerler.Count;

            return View();
        }


        public async Task<IActionResult> Klinikler()
        {
            var liste = await _yonetimService.TumKlinikleriGetirAsync();
            return View(liste);
        }

        // GET formu gösterir, POST kaydeder
        [HttpGet]
        public IActionResult KlinikEkle()
        {
            return View(new Klinik());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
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
            return RedirectToAction(nameof(Klinikler));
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
        // İlişkili kayıt varsa servis silmez, nedenini döner
        public async Task<IActionResult> KlinikSil(int id)
        {
            var sonuc = await _yonetimService.KlinikSilAsync(id);
            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Klinikler));
        }


        // Hizmet işlemleri
        public async Task<IActionResult> Hizmetler()
        {
            var liste = await _yonetimService.TumHizmetleriGetirAsync();
            return View(liste);
        }

        [HttpGet]
        public async Task<IActionResult> HizmetEkle()
        {
            await KlinikleriDropdownDoldurAsync();
            return View(new Hizmet { SureDakika = 30 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HizmetEkle(Hizmet model)
        {
            if (!ModelState.IsValid)
            {
                await KlinikleriDropdownDoldurAsync(model.KlinikId);
                return View(model);
            }

            var sonuc = await _yonetimService.HizmetEkleAsync(model);
            if (!sonuc.Basarili)
            {
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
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


        // Veteriner işlemleri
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

            // Haftanın 7 günü hazırlanır, kayıtlı günler işaretlenir
            var haftalikProgram = VeterinerOlusturViewModel.VarsayilanHaftalikProgram();
            foreach (var gunItem in haftalikProgram)
            {
                var kayitli = vet.MusaitlikSaatleri.FirstOrDefault(m => m.Gun == gunItem.Gun);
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
                SeciliHizmetIdler = vet.VerebildigiHizmetler.Select(h => h.Id).ToList(),
                CalismaSaatleri = haftalikProgram
            };

            await VeterinerFormVerileriniDoldurAsync(vet.KlinikId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VeterinerDuzenle(VeterinerDuzenleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await VeterinerFormVerileriniDoldurAsync(model.KlinikId);
                return View(model);
            }

            var sonuc = await _yonetimService.VeterinerGuncelleAsync(model);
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
            var sonuc = await _yonetimService.VeterinerSilAsync(id);
            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Veterinerler));
        }

        // Formdaki klinik listesi
        private async Task KlinikleriDropdownDoldurAsync(int? seciliKlinikId = null)
        {
            var klinikler = await _yonetimService.TumKlinikleriGetirAsync();
            ViewBag.Klinikler = new SelectList(klinikler, "Id", "Ad", seciliKlinikId);
        }

        // Veteriner formu için klinik ve hizmet listeleri
        private async Task VeterinerFormVerileriniDoldurAsync(int? seciliKlinikId = null)
        {
            await KlinikleriDropdownDoldurAsync(seciliKlinikId);
            ViewBag.TumHizmetler = await _yonetimService.TumHizmetleriGetirAsync();
        }
    }
}