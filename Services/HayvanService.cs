using Microsoft.EntityFrameworkCore; // Entity Framework Core'un DbContext ve LINQ sorgularını kullanmak için gerekli namespace
using VeterinerKlinikSistemi.Data; // Uygulamanın veri erişim katmanını temsil eden namespace, ApplicationDbContext sınıfını içerir
using VeterinerKlinikSistemi.Models.Entities; // Evcil hayvan ve aşı kaydı gibi varlıkları içeren modellerin bulunduğu namespace
using VeterinerKlinikSistemi.Models.ViewModels; // Evcil hayvan ve aşı kaydı ile ilgili form verilerini içeren view model'lerin bulunduğu namespace

namespace VeterinerKlinikSistemi.Services
{
    public class HayvanService : IHayvanService
    {
        private readonly ApplicationDbContext _context; // Uygulamanın veri tabanına erişim sağlayan DbContext örneği, veritabanı işlemlerini gerçekleştirmek için kullanılır
        private readonly IWebHostEnvironment _env; // Uygulamanın çalışma ortamını temsil eden IWebHostEnvironment örneği, dosya yolları ve web kök dizini gibi bilgileri almak için kullanılır

        private static readonly string[] IzinVerilenUzantilar = { ".jpg", ".jpeg", ".png", ".webp" }; // Yalnızca bu uzantılara sahip dosyaların yüklenmesine izin verilir
        private const long MaksimumDosyaBoyutu = 5 * 1024 * 1024; // 5 MB // Maksimum dosya boyutu sınırı, yüklenen dosyanın boyutu bu değeri aşarsa hata döndürülür. Nasıl hesaplanır?: 5 MB = 5 * 1024 KB = 5 * 1024 * 1024 bytes

        public HayvanService(ApplicationDbContext context, IWebHostEnvironment env)
        { // Dependency Injection ile ApplicationDbContext ve IWebHostEnvironment örneklerini alır ve sınıfın özel alanlarına atar. Bu sayede servis, veritabanı işlemleri ve dosya yönetimi için gerekli olan bağımlılıkları kullanabilir.
            _context = context;
            _env = env;
        }

        public async Task<List<EvcilHayvan>> KullanicininHayvanlariniGetirAsync(string sahipId) // Belirli bir kullanıcının sahip olduğu evcil hayvanları getiren metot, sahipId parametresi ile çalışır
        {
            return await _context.EvcilHayvanlar
                .Include(h => h.AsiKayitlari)
                .Where(h => h.SahipId == sahipId)
                .OrderBy(h => h.Ad)
                .ToListAsync();
        }

        public async Task<EvcilHayvan?> HayvanDetayGetirAsync(int hayvanId, string sahipId) // Belirli bir evcil hayvanın detaylarını getiren metot, hayvanId ve sahipId parametreleri ile çalışır
        {
            // IDOR Koruması: Yalnızca SahipId eşleşiyorsa kayıt döner
            return await _context.EvcilHayvanlar
                .Include(h => h.AsiKayitlari.OrderByDescending(a => a.YapildigiTarih))
                .Include(h => h.Randevular)
                    .ThenInclude(r => r.Hizmet)
                .Include(h => h.Randevular)
                    .ThenInclude(r => r.VeterinerHekim)
                .FirstOrDefaultAsync(h => h.Id == hayvanId && h.SahipId == sahipId);
        }

        public async Task<(bool Basarili, string Mesaj)> HayvanEkleAsync(EvcilHayvanFormViewModel model, string sahipId) // Yeni bir evcil hayvan ekleyen metot, model ve sahipId parametreleri ile çalışır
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

            _context.EvcilHayvanlar.Add(yeniHayvan);
            await _context.SaveChangesAsync();
            return (true, "Evcil hayvan kaydı başarıyla oluşturuldu.");
        }

        public async Task<(bool Basarili, string Mesaj)> HayvanGuncelleAsync(EvcilHayvanFormViewModel model, string sahipId) // Mevcut bir evcil hayvanın bilgilerini güncelleyen metot, model ve sahipId parametreleri ile çalışır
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

        public async Task<(bool Basarili, string Mesaj)> HayvanSilAsync(int hayvanId, string sahipId) // Belirli bir evcil hayvanı silen metot, hayvanId ve sahipId parametreleri ile çalışır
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

        // ==================== AŞI TAKVİMİ İŞLEMLERİ ====================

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
                SonrakiDozTarihi = null, // Sonraki doz yalnızca veteriner hekim tarafından belirlenir
                VeterinerOnayliMi = false,
                EvcilHayvanId = model.EvcilHayvanId
            };

            _context.AsiKayitlari.Add(yeniAsi);
            await _context.SaveChangesAsync();
            return (true, "Geçmiş aşı beyanı takvime eklendi.");
        }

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
                VeterinerOnayliMi = true, // Klinik resmi kaydı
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

            if (asi.VeterinerOnayliMi)
            {
                return (false, "Klinik onaylı resmi aşı kayıtları hayvan sahibi tarafından silinemez.");
            }

            _context.AsiKayitlari.Remove(asi);
            await _context.SaveChangesAsync();
            return (true, "Aşı beyanı silindi.");
        }

        // Hayvan sahibinin düzenleme formunu doldurmak için aşı beyanını getirir.
        // IDOR Koruması: Yalnızca kullanıcının kendi hayvanına ait "Sahip Beyanı" kayıtları döner.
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

        // Hayvan sahibi yalnızca kendi eklediği "Sahip Beyanı" kaydını güncelleyebilir; klinik onaylı kayıtlar değiştirilemez.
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
            // EvcilHayvanId formdan alınmaz: kayıt başka bir hayvana taşınamaz.

            await _context.SaveChangesAsync();
            return (true, "Aşı beyanı güncellendi.");
        }

        // Veteriner hekimin resmi (klinik onaylı) aşı kaydını güncellemesi.
        // Yetki (randevu hekime mi ait, aşı o randevudaki hastaya mı ait) RandevuService içinde kontrol edilir.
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

        // ==================== DOSYA YARDIMCI METOTLARI ====================

        private async Task<(bool Basarili, string HataVeyaYol)> FotografKaydetAsync(IFormFile dosya) // Evcil hayvan fotoğrafını kaydeden metot, dosya boyutu ve uzantısını kontrol eder, ardından dosyayı sunucuda belirli bir klasöre kaydeder ve dosyanın yolunu döndürür
        {
            if (dosya.Length > MaksimumDosyaBoyutu)
            {
                return (false, "Fotoğraf boyutu en fazla 5 MB olabilir.");
            }

            var uzanti = Path.GetExtension(dosya.FileName).ToLowerInvariant(); // Dosyanın uzantısını küçük harflerle alır ve geçerli uzantılarla karşılaştırmak için kullanılır
            if (!IzinVerilenUzantilar.Contains(uzanti))
            {
                return (false, "Yalnızca .jpg, .jpeg, .png veya .webp formatında fotoğraf yükleyebilirsiniz.");
            }

            var yuklemeKlasoru = Path.Combine(_env.WebRootPath, "uploads", "hayvanlar"); // Fotoğrafların kaydedileceği klasörün tam yolunu oluşturur, WebRootPath ile web kök dizinine erişir ve "uploads/hayvanlar" alt klasörünü ekler
            Directory.CreateDirectory(yuklemeKlasoru); // Klasör yoksa oluşturur, böylece dosya kaydedilmeden önce gerekli klasör yapısı hazır olur

            var benzersizAd = $"{Guid.NewGuid()}{uzanti}"; // Dosya adını benzersiz yapmak için GUID kullanır ve dosya uzantısını ekler, böylece aynı ada sahip dosyaların üzerine yazılmasını önler
            var tamYol = Path.Combine(yuklemeKlasoru, benzersizAd); // Dosyanın tam yolunu oluşturur, böylece dosya kaydedileceği konumu belirler

            await using var akis = new FileStream(tamYol, FileMode.Create); // Dosyayı oluşturmak ve yazmak için FileStream kullanır, FileMode.Create ile dosya yoksa oluşturur, varsa üzerine yazar
            await dosya.CopyToAsync(akis);

            return (true, $"/uploads/hayvanlar/{benzersizAd}"); // Dosyanın web üzerinden erişilebilecek yolunu döndürür, böylece kullanıcılar fotoğrafı görüntüleyebilir veya indirebilir     
        }

        private void EskiFotografiSil(string? fotoUrl) // Mevcut evcil hayvanın eski fotoğrafını silen metot, fotoUrl parametresi ile çalışır ve dosya sisteminde belirtilen yolu kontrol ederek dosyayı siler
        {
            if (string.IsNullOrWhiteSpace(fotoUrl)) // Fotoğraf URL'si boş veya null ise silme işlemi yapılmaz, böylece gereksiz dosya silme hatalarının önüne geçilir
            {
                return;
            }

            var goreceliYol = fotoUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar); // Fotoğraf URL'sini sunucu dosya sistemine uygun hale getirir, böylece Path.Combine ile doğru dosya yolunu oluşturabilir.
            var tamYol = Path.Combine(_env.WebRootPath, goreceliYol); // Fotoğrafın tam yolunu oluşturur, WebRootPath ile web kök dizinine erişir ve göreceli yolu ekler

            if (File.Exists(tamYol)) // Dosya mevcutsa silme işlemi yapılır, böylece dosya sisteminde gereksiz dosyaların birikmesi önlenir
            {
                File.Delete(tamYol); // Dosyayı siler, böylece eski fotoğrafın sunucuda yer kaplaması engellenir
            }
        }
    }
}