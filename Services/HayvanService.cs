using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Data;
using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Models.ViewModels;

namespace VeterinerKlinikSistemi.Services
{
    // Evcil hayvan, aşı ve fotoğraf işlemleri
    public class HayvanService : IHayvanService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        // Fotoğraf için izin verilen türler ve en fazla 5 MB
        private static readonly string[] IzinVerilenUzantilar = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaksimumDosyaBoyutu = 5 * 1024 * 1024;

        public HayvanService(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // Yalnızca bu üyenin hayvanları
        public async Task<List<EvcilHayvan>> KullanicininHayvanlariniGetirAsync(string sahipId)
        {
            return await _context.EvcilHayvanlar
                .Include(h => h.AsiKayitlari)
                .Where(h => h.SahipId == sahipId)
                .OrderBy(h => h.Ad)
                .ToListAsync();
        }

        public async Task<EvcilHayvan?> HayvanDetayGetirAsync(int hayvanId, string sahipId)
        {
            return await _context.EvcilHayvanlar
                .Include(h => h.AsiKayitlari.OrderByDescending(a => a.YapildigiTarih))
                .Include(h => h.Randevular)
                    .ThenInclude(r => r.Hizmet)
                .Include(h => h.Randevular)
                    .ThenInclude(r => r.VeterinerHekim)
                .FirstOrDefaultAsync(h => h.Id == hayvanId && h.SahipId == sahipId);
        }

        public async Task<(bool Basarili, string Mesaj)> HayvanEkleAsync(EvcilHayvanFormViewModel model, string sahipId)
        {
            if (model.DogumTarihi > DateOnly.FromDateTime(DateTime.Today))
            {
                return (false, "Doğum tarihi bugünden ileri bir tarih olamaz.");
            }

            string? fotoUrl = null;
            if (model.Fotograf != null && model.Fotograf.Length > 0)
            {
                var yuklemeSonuc = await FotografKaydetAsync(model.Fotograf);
                if (!yuklemeSonuc.Basarili)
                {
                    return (false, yuklemeSonuc.HataVeyaYol);
                }
                fotoUrl = yuklemeSonuc.HataVeyaYol;
            }

            var yeniHayvan = new EvcilHayvan
            {
                Ad = model.Ad.Trim(),
                Tur = model.Tur.Trim(),
                Irk = model.Irk.Trim(),
                DogumTarihi = model.DogumTarihi,
                Kilo = model.Kilo,
                FotoUrl = fotoUrl,
                SahipId = sahipId
            };

            // Add yalnızca işaretler, SaveChangesAsync veritabanına yazar
            _context.EvcilHayvanlar.Add(yeniHayvan);
            await _context.SaveChangesAsync();
            return (true, "Evcil hayvan kaydı başarıyla oluşturuldu.");
        }

        public async Task<(bool Basarili, string Mesaj)> HayvanGuncelleAsync(EvcilHayvanFormViewModel model, string sahipId)
        {
            if (model.DogumTarihi > DateOnly.FromDateTime(DateTime.Today))
            {
                return (false, "Doğum tarihi bugünden ileri bir tarih olamaz.");
            }

            var mevcut = await _context.EvcilHayvanlar
                .FirstOrDefaultAsync(h => h.Id == model.Id && h.SahipId == sahipId);

            if (mevcut == null)
            {
                return (false, "Evcil hayvan bulunamadı veya bu işlem için yetkiniz yok.");
            }

            if (model.Fotograf != null && model.Fotograf.Length > 0)
            {
                var yuklemeSonuc = await FotografKaydetAsync(model.Fotograf);
                if (!yuklemeSonuc.Basarili)
                {
                    return (false, yuklemeSonuc.HataVeyaYol);
                }

                // Yeni fotoğraf geldiyse eskisi diskten silinir
                EskiFotografiSil(mevcut.FotoUrl);
                mevcut.FotoUrl = yuklemeSonuc.HataVeyaYol;
            }

            mevcut.Ad = model.Ad.Trim();
            mevcut.Tur = model.Tur.Trim();
            mevcut.Irk = model.Irk.Trim();
            mevcut.DogumTarihi = model.DogumTarihi;
            mevcut.Kilo = model.Kilo;

            await _context.SaveChangesAsync();
            return (true, "Evcil hayvan bilgileri güncellendi.");
        }

        // Sorguda sahipId olduğu için başkasının hayvanı silinemez
        public async Task<(bool Basarili, string Mesaj)> HayvanSilAsync(int hayvanId, string sahipId)
        {
            var mevcut = await _context.EvcilHayvanlar
                .FirstOrDefaultAsync(h => h.Id == hayvanId && h.SahipId == sahipId);

            if (mevcut == null)
            {
                return (false, "Evcil hayvan bulunamadı veya bu işlem için yetkiniz yok.");
            }

            EskiFotografiSil(mevcut.FotoUrl);
            _context.EvcilHayvanlar.Remove(mevcut);
            await _context.SaveChangesAsync();
            return (true, "Evcil hayvan kaydı silindi.");
        }


        // Üyenin geçmiş aşı beyanı
        public async Task<(bool Basarili, string Mesaj)> AsiKaydiEkleAsync(GecmisAsiBeyaniViewModel model, string sahipId)
        {
            var hayvanSahibiMi = await _context.EvcilHayvanlar
                .AnyAsync(h => h.Id == model.EvcilHayvanId && h.SahipId == sahipId);

            if (!hayvanSahibiMi)
            {
                return (false, "Seçilen evcil hayvan bulunamadı veya bu işlem için yetkiniz yok.");
            }

            if (model.YapildigiTarih > DateOnly.FromDateTime(DateTime.Today))
            {
                return (false, "Geçmiş aşı beyanında yapıldığı tarih bugünden ileri olamaz.");
            }


            var yeniAsi = new AsiKaydi
            {
                AsiAdi = model.AsiAdi.Trim(),
                YapildigiTarih = model.YapildigiTarih,
                SonrakiDozTarihi = null,
                // Üye beyanı klinik onaylı sayılmaz
                VeterinerOnayliMi = false,
                EvcilHayvanId = model.EvcilHayvanId
            };

            _context.AsiKayitlari.Add(yeniAsi);
            await _context.SaveChangesAsync();
            return (true, "Geçmiş aşı beyanı takvime eklendi.");
        }

        // Hekimin girdiği aşı klinik onaylı olur
        public async Task<(bool Basarili, string Mesaj)> VeterinerAsiKaydiEkleAsync(AsiKaydiEkleViewModel model)
        {
            var hayvanVarMi = await _context.EvcilHayvanlar
                .AnyAsync(h => h.Id == model.EvcilHayvanId);

            if (!hayvanVarMi)
            {
                return (false, "Evcil hayvan kaydı bulunamadı.");
            }

            if (model.SonrakiDozTarihi.HasValue && model.SonrakiDozTarihi.Value <= model.YapildigiTarih)
            {
                return (false, "Sonraki doz tarihi, aşının yapıldığı tarihten sonra olmalıdır.");
            }

            if (model.YapildigiTarih > DateOnly.FromDateTime(DateTime.Today))
            {
                return (false, "Aşı kaydı için yapıldığı tarih bugünden ileri olamaz.");
            }

            var yeniAsi = new AsiKaydi
            {
                AsiAdi = model.AsiAdi.Trim(),
                YapildigiTarih = model.YapildigiTarih,
                SonrakiDozTarihi = model.SonrakiDozTarihi,
                VeterinerOnayliMi = true,
                EvcilHayvanId = model.EvcilHayvanId
            };

            _context.AsiKayitlari.Add(yeniAsi);
            await _context.SaveChangesAsync();
            return (true, "Resmi klinik aşı kaydı hastanın karnesine işlendi.");
        }

        public async Task<(bool Basarili, string Mesaj)> AsiKaydiSilAsync(int asiId, string sahipId)
        {
            var asi = await _context.AsiKayitlari
                .Include(a => a.EvcilHayvan)
                .FirstOrDefaultAsync(a => a.Id == asiId && a.EvcilHayvan!.SahipId == sahipId);

            if (asi == null)
            {
                return (false, "Aşı kaydı bulunamadı veya bu işlem için yetkiniz yok.");
            }

            // Üye resmi kaydı silemez
            if (asi.VeterinerOnayliMi)
            {
                return (false, "Klinik onaylı resmi aşı kayıtları hayvan sahibi tarafından silinemez.");
            }

            _context.AsiKayitlari.Remove(asi);
            await _context.SaveChangesAsync();
            return (true, "Aşı beyanı silindi.");
        }

        // Yalnızca kendi beyanı düzenlenebilir
        public async Task<AsiBeyaniDuzenleViewModel?> AsiBeyaniDuzenleModeliGetirAsync(int asiId, string sahipId)
        {
            var asi = await _context.AsiKayitlari
                .AsNoTracking()
                .Include(a => a.EvcilHayvan)
                .FirstOrDefaultAsync(a => a.Id == asiId
                                          && a.EvcilHayvan!.SahipId == sahipId
                                          && !a.VeterinerOnayliMi);

            if (asi == null)
            {
                return null;
            }

            return new AsiBeyaniDuzenleViewModel
            {
                Id = asi.Id,
                EvcilHayvanId = asi.EvcilHayvanId,
                HayvanAdi = asi.EvcilHayvan!.Ad,
                AsiAdi = asi.AsiAdi,
                YapildigiTarih = asi.YapildigiTarih
            };
        }

        public async Task<(bool Basarili, string Mesaj)> AsiBeyaniGuncelleAsync(AsiBeyaniDuzenleViewModel model, string sahipId)
        {
            var asi = await _context.AsiKayitlari
                .Include(a => a.EvcilHayvan)
                .FirstOrDefaultAsync(a => a.Id == model.Id && a.EvcilHayvan!.SahipId == sahipId);

            if (asi == null)
            {
                return (false, "Aşı kaydı bulunamadı veya bu işlem için yetkiniz yok.");
            }

            if (asi.VeterinerOnayliMi)
            {
                return (false, "Klinik onaylı resmi aşı kayıtları hayvan sahibi tarafından düzenlenemez.");
            }

            if (model.YapildigiTarih > DateOnly.FromDateTime(DateTime.Today))
            {
                return (false, "Geçmiş aşı beyanında yapıldığı tarih bugünden ileri olamaz.");
            }

            asi.AsiAdi = model.AsiAdi.Trim();
            asi.YapildigiTarih = model.YapildigiTarih;

            await _context.SaveChangesAsync();
            return (true, "Aşı beyanı güncellendi.");
        }

        // Hekim yalnızca klinik onaylı kaydı düzenler
        public async Task<(bool Basarili, string Mesaj)> VeterinerAsiKaydiGuncelleAsync(AsiKaydiDuzenleViewModel model)
        {
            var asi = await _context.AsiKayitlari
                .FirstOrDefaultAsync(a => a.Id == model.Id && a.EvcilHayvanId == model.EvcilHayvanId);

            if (asi == null)
            {
                return (false, "Aşı kaydı bulunamadı.");
            }

            if (!asi.VeterinerOnayliMi)
            {
                return (false, "Sahip beyanı kayıtları veteriner hekim tarafından düzenlenemez.");
            }

            if (model.YapildigiTarih > DateOnly.FromDateTime(DateTime.Today))
            {
                return (false, "Aşı kaydı için yapıldığı tarih bugünden ileri olamaz.");
            }

            if (model.SonrakiDozTarihi.HasValue && model.SonrakiDozTarihi.Value <= model.YapildigiTarih)
            {
                return (false, "Sonraki doz tarihi, aşının yapıldığı tarihten sonra olmalıdır.");
            }

            asi.AsiAdi = model.AsiAdi.Trim();
            asi.YapildigiTarih = model.YapildigiTarih;
            asi.SonrakiDozTarihi = model.SonrakiDozTarihi;

            await _context.SaveChangesAsync();
            return (true, "Klinik onaylı aşı kaydı güncellendi.");
        }


        private async Task<(bool Basarili, string HataVeyaYol)> FotografKaydetAsync(IFormFile dosya)
        {
            if (dosya.Length > MaksimumDosyaBoyutu)
            {
                return (false, "Fotoğraf boyutu en fazla 5 MB olabilir.");
            }

            // Uzantı kontrolü
            var uzanti = Path.GetExtension(dosya.FileName).ToLowerInvariant();
            if (!IzinVerilenUzantilar.Contains(uzanti))
            {
                return (false, "Yalnızca .jpg, .jpeg, .png veya .webp formatında fotoğraf yükleyebilirsiniz.");
            }

            var yuklemeKlasoru = Path.Combine(_env.WebRootPath, "uploads", "hayvanlar");
            Directory.CreateDirectory(yuklemeKlasoru);

            // Aynı isimli dosyalar birbirini ezmesin diye Guid ile adlandırılır
            var benzersizAd = $"{Guid.NewGuid()}{uzanti}";
            var tamYol = Path.Combine(yuklemeKlasoru, benzersizAd);

            await using var akis = new FileStream(tamYol, FileMode.Create);
            await dosya.CopyToAsync(akis);

            return (true, $"/uploads/hayvanlar/{benzersizAd}");
        }

        // wwwroot altındaki dosyayı siler
        private void EskiFotografiSil(string? fotoUrl)
        {
            if (string.IsNullOrWhiteSpace(fotoUrl))
            {
                return;
            }

            var goreceliYol = fotoUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var tamYol = Path.Combine(_env.WebRootPath, goreceliYol);

            if (File.Exists(tamYol))
            {
                File.Delete(tamYol);
            }
        }
    }
}