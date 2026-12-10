using Microsoft.AspNetCore.Identity; // Veteriner hekim oluşturma ve silme işlemlerinde Identity kullanıcı yönetimi için UserManager<AppUser> kullanıyoruz. Bu nedenle, AppUser sınıfını ve UserManager'ı kullanabilmek için Microsoft.AspNetCore.Identity namespace'ini ekledik.
using Microsoft.EntityFrameworkCore; // Entity Framework Core kullanarak veritabanı işlemlerini gerçekleştireceğiz.
using VeterinerKlinikSistemi.Data; // ApplicationDbContext sınıfını kullanabilmek için VeterinerKlinikSistemi.Data namespace'ini ekledik.
using VeterinerKlinikSistemi.Models.Entities; // Klinik, Hizmet, VeterinerHekim ve HekimMusaitlik gibi entity sınıflarını kullanabilmek için VeterinerKlinikSistemi.Models.Entities namespace'ini ekledik.
using VeterinerKlinikSistemi.Models.ViewModels; // VeterinerOlusturViewModel ve VeterinerDuzenleViewModel gibi view model sınıflarını kullanabilmek için VeterinerKlinikSistemi.Models.ViewModels namespace'ini ekledik. 
using System.Text.Json;

namespace VeterinerKlinikSistemi.Services //
{
    public class KlinikYonetimService : IKlinikYonetimService
    {
        private readonly ApplicationDbContext _context; // Veritabanı işlemleri için ApplicationDbContext sınıfını kullanabilmek için _context adında bir alan tanımladık.
        private readonly UserManager<AppUser> _userManager; // Veteriner hekim oluşturma ve silme işlemlerinde Identity kullanıcı yönetimi için UserManager<AppUser> kullanabilmek için _userManager adında bir alan tanımladık.

        public KlinikYonetimService(ApplicationDbContext context, UserManager<AppUser> userManager) // KlinikYonetimService sınıfının constructor'ı. Dependency Injection ile ApplicationDbContext ve UserManager<AppUser> nesnelerini alır ve ilgili alanlara atar.
        {
            _context = context;
            _userManager = userManager;
        }

        // ==================== KLİNİK İŞLEMLERİ ====================

        public async Task<List<Klinik>> TumKlinikleriGetirAsync()
        {
            return await _context.Klinikler
                .Include(k => k.Hizmetler)
                .Include(k => k.VeterinerHekimler)
                .OrderBy(k => k.Ad)
                .ToListAsync();
        }

        public async Task<Klinik?> KlinikGetirAsync(int id)
        {
            return await _context.Klinikler
                .Include(k => k.Hizmetler)
                .Include(k => k.VeterinerHekimler)
                .FirstOrDefaultAsync(k => k.Id == id);
        }

        public async Task<(bool Basarili, string Mesaj)> KlinikEkleAsync(Klinik klinik)
        {
            if (klinik.AcilisSaati >= klinik.KapanisSaati)
            {
                return (false, "Açılış saati kapanış saatinden önce olmalıdır.");
            }

            _context.Klinikler.Add(klinik); // Yeni klinik kaydını veritabanına ekler. Bu, DbSet<Klinik> üzerinden Klinik tablosuna yeni bir kayıt eklemeyi sağlar.
            await _context.SaveChangesAsync(); // Veritabanına ekleme işlemini kaydeder. Bu, yeni klinik kaydının veritabanına yazılmasını sağlar.
            return (true, "Klinik başarıyla eklendi.");
        }

        public async Task<(bool Basarili, string Mesaj)> KlinikGuncelleAsync(Klinik klinik)
        {
            if (klinik.AcilisSaati >= klinik.KapanisSaati)
            {
                return (false, "Açılış saati kapanış saatinden önce olmalıdır.");
            }

            var mevcut = await _context.Klinikler.FindAsync(klinik.Id);
            if (mevcut == null)
            {
                return (false, "Güncellenecek klinik bulunamadı.");
            }

            mevcut.Ad = klinik.Ad.Trim();
            mevcut.Adres = klinik.Adres.Trim();
            mevcut.Telefon = klinik.Telefon.Trim();
            mevcut.AcilisSaati = klinik.AcilisSaati;
            mevcut.KapanisSaati = klinik.KapanisSaati;

            await _context.SaveChangesAsync();
            return (true, "Klinik bilgileri güncellendi.");
        }

        public async Task<(bool Basarili, string Mesaj)> KlinikSilAsync(int id)
        {
            var klinik = await _context.Klinikler
                .Include(k => k.Hizmetler)
                .Include(k => k.VeterinerHekimler)
                .FirstOrDefaultAsync(k => k.Id == id);

            if (klinik == null)
            {
                return (false, "Klinik bulunamadı.");
            }

            if (klinik.Hizmetler.Any() || klinik.VeterinerHekimler.Any())
            {
                return (false, "Bu kliniğe bağlı hizmet veya veteriner hekim kayıtları olduğu için silinemez.");
            }

            _context.Klinikler.Remove(klinik);
            await _context.SaveChangesAsync();
            return (true, "Klinik silindi.");
        }

        // ==================== HİZMET İŞLEMLERİ ====================

        public async Task<List<Hizmet>> TumHizmetleriGetirAsync(int? klinikId = null)
        {
            var sorgu = _context.Hizmetler
                .Include(h => h.Klinik)
                .AsQueryable(); // AsQueryable() kullanarak sorguyu IQueryable<Hizmet> tipine dönüştürdük, böylece opsiyonel filtreleme yapabiliriz.

            if (klinikId.HasValue)
            {
                sorgu = sorgu.Where(h => h.KlinikId == klinikId.Value); // Eğer klinikId parametresi verilmişse, sorguyu sadece o klinikId'ye sahip hizmetlerle filtreliyoruz.
            }

            return await sorgu.OrderBy(h => h.Klinik!.Ad).ThenBy(h => h.Ad).ToListAsync(); // Klinik adına göre, ardından hizmet adına göre sıralama yapıyoruz ve sonuçları liste olarak döndürüyoruz.
        }

        public async Task<Hizmet?> HizmetGetirAsync(int id)
        {
            return await _context.Hizmetler
                .Include(h => h.Klinik)
                .FirstOrDefaultAsync(h => h.Id == id); // Belirli bir hizmeti getiriyoruz, eğer bulunamazsa null dönecek.
        }

        public async Task<(bool Basarili, string Mesaj)> HizmetEkleAsync(Hizmet hizmet)
        {
            var klinikVarMi = await _context.Klinikler.AnyAsync(k => k.Id == hizmet.KlinikId); // Hizmet eklenmeden önce, hizmetin ait olduğu klinikId'nin veritabanında mevcut olup olmadığını kontrol ediyoruz. Eğer klinik bulunamazsa, hizmet eklenemez ve kullanıcıya bir hata mesajı döneriz.
            if (!klinikVarMi)
            {
                return (false, "Seçilen klinik bulunamadı.");
            }

            _context.Hizmetler.Add(hizmet);
            await _context.SaveChangesAsync();
            return (true, "Hizmet başarıyla eklendi.");
        }

        public async Task<(bool Basarili, string Mesaj)> HizmetGuncelleAsync(Hizmet hizmet)
        {
            var mevcut = await _context.Hizmetler.FindAsync(hizmet.Id);
            if (mevcut == null)
            {
                return (false, "Güncellenecek hizmet bulunamadı.");
            }

            mevcut.Ad = hizmet.Ad.Trim();
            mevcut.Aciklama = hizmet.Aciklama?.Trim();
            mevcut.SureDakika = hizmet.SureDakika;
            mevcut.Ucret = hizmet.Ucret;
            mevcut.KlinikId = hizmet.KlinikId;

            await _context.SaveChangesAsync();
            return (true, "Hizmet bilgileri güncellendi.");
        }

        public async Task<(bool Basarili, string Mesaj)> HizmetSilAsync(int id)
        {
            var hizmet = await _context.Hizmetler.FindAsync(id);
            if (hizmet == null)
            {
                return (false, "Hizmet bulunamadı.");
            }

            // Geçmiş randevularda kullanıldıysa veritabanı bütünlüğü gereği silinemez
            var randevudaKullanildiMi = await _context.Randevular.AnyAsync(r => r.HizmetId == id);
            if (randevudaKullanildiMi)
            {
                return (false, "Bu hizmete ait randevu kayıtları bulunduğu için silinemez.");
            }

            _context.Hizmetler.Remove(hizmet);
            await _context.SaveChangesAsync();
            return (true, "Hizmet silindi.");
        }

        // ==================== VETERİNER HEKİM İŞLEMLERİ ====================

        public async Task<List<VeterinerHekim>> TumVeterinerleriGetirAsync(int? klinikId = null)
        {
            var sorgu = _context.VeterinerHekimler
                .Include(v => v.Klinik)
                .Include(v => v.AppUser)
                .Include(v => v.VerebildigiHizmetler)
                .Include(v => v.MusaitlikSaatleri)
                .AsQueryable();

            if (klinikId.HasValue)
            {
                sorgu = sorgu.Where(v => v.KlinikId == klinikId.Value);
            }

            return await sorgu.OrderBy(v => v.Ad).ThenBy(v => v.Soyad).ToListAsync(); // Veteriner hekimleri ada ve soyada göre sıralayarak liste olarak döndürüyoruz.
        }

        public async Task<VeterinerHekim?> VeterinerGetirAsync(int id)
        {
            return await _context.VeterinerHekimler
                .Include(v => v.Klinik)
                .Include(v => v.AppUser)
                .Include(v => v.VerebildigiHizmetler)
                .Include(v => v.MusaitlikSaatleri)
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<(bool Basarili, string Mesaj)> VeterinerOlusturAsync(VeterinerOlusturViewModel model)
        {
            var klinik = await _context.Klinikler.FindAsync(model.KlinikId);
            if (klinik == null)
            {
                return (false, "Seçilen klinik bulunamadı.");
            }

            // İş Kuralı: Hekim müsaitlik saatleri klinik çalışma saatleri dışında olamaz
            var saatKontrol = MusaitlikSaatleriniDogrula(model.CalismaSaatleri, klinik);
            if (!saatKontrol.Gecerli)
            {
                return (false, saatKontrol.HataMesaji);
            }

            var temizEmail = model.Email.Trim();
            var kullanici = await _userManager.FindByEmailAsync(temizEmail);

            if (kullanici != null)
            {
                // Kullanıcı zaten sistemde varsa başka bir klinikte hekim olup olmadığını denetle
                var zatenHekimMi = await _context.VeterinerHekimler
                    .AnyAsync(v => v.AppUserId == kullanici.Id);

                if (zatenHekimMi)
                {
                    return (false, "Bu e-posta adresine sahip veteriner hekim sistemde zaten kayıtlı.");
                }

                kullanici.Ad = model.Ad.Trim();
                kullanici.Soyad = model.Soyad.Trim();
                await _userManager.UpdateAsync(kullanici);
            }
            else
            {
                kullanici = new AppUser
                {
                    UserName = temizEmail,
                    Email = temizEmail,
                    Ad = model.Ad.Trim(),
                    Soyad = model.Soyad.Trim(),
                    EmailConfirmed = true
                };

                var kullaniciSonuc = await _userManager.CreateAsync(kullanici, model.Parola);
                if (!kullaniciSonuc.Succeeded)
                {
                    var hatalar = string.Join(" ", kullaniciSonuc.Errors.Select(e => e.Description));
                    return (false, $"Kullanıcı hesabı oluşturulamadı: {hatalar}");
                }
            }

            if (!await _userManager.IsInRoleAsync(kullanici, "Veteriner"))
            {
                await _userManager.AddToRoleAsync(kullanici, "Veteriner");
            }

            // Kliniğin henüz bir sahibi yoksa ilk atanan hekimi klinik sahibi yap
            if (string.IsNullOrEmpty(klinik.SahipUserId))
            {
                klinik.SahipUserId = kullanici.Id;
            }

            var seciliHizmetler = await _context.Hizmetler
                .Where(h => model.SeciliHizmetIdler.Contains(h.Id) && h.KlinikId == model.KlinikId)
                .ToListAsync();

            var veteriner = new VeterinerHekim
            {
                Ad = model.Ad.Trim(),
                Soyad = model.Soyad.Trim(),
                UzmanlikAlani = model.UzmanlikAlani.Trim(),
                AppUserId = kullanici.Id,
                KlinikId = model.KlinikId,
                VerebildigiHizmetler = seciliHizmetler
            };

            foreach (var gun in model.CalismaSaatleri.Where(g => g.CalisiyorMu))
            {
                veteriner.MusaitlikSaatleri.Add(new HekimMusaitlik
                {
                    Gun = gun.Gun,
                    BaslangicSaati = gun.BaslangicSaati,
                    BitisSaati = gun.BitisSaati
                });
            }

            _context.VeterinerHekimler.Add(veteriner);
            await _context.SaveChangesAsync();

            return (true, "Veteriner hekim hesabı ve çalışma programı oluşturuldu.");
        }

        public async Task<(bool Basarili, string Mesaj)> VeterinerGuncelleAsync(VeterinerDuzenleViewModel model)
        {
            var klinik = await _context.Klinikler.FindAsync(model.KlinikId);
            if (klinik == null)
            {
                return (false, "Seçilen klinik bulunamadı.");
            }

            var saatKontrol = MusaitlikSaatleriniDogrula(model.CalismaSaatleri, klinik);
            if (!saatKontrol.Gecerli)
            {
                return (false, saatKontrol.HataMesaji);
            }

            var mevcut = await _context.VeterinerHekimler
                .Include(v => v.AppUser)
                .Include(v => v.VerebildigiHizmetler)
                .Include(v => v.MusaitlikSaatleri)
                .FirstOrDefaultAsync(v => v.Id == model.Id);

            if (mevcut == null)
            {
                return (false, "Güncellenecek veteriner hekim bulunamadı.");
            }

            mevcut.Ad = model.Ad.Trim();
            mevcut.Soyad = model.Soyad.Trim();
            mevcut.UzmanlikAlani = model.UzmanlikAlani.Trim();
            mevcut.KlinikId = model.KlinikId;

            if (mevcut.AppUser != null)
            {
                mevcut.AppUser.Ad = mevcut.Ad;
                mevcut.AppUser.Soyad = mevcut.Soyad;
            }

            // Verebildiği hizmetleri güncelle
            mevcut.VerebildigiHizmetler.Clear();
            var seciliHizmetler = await _context.Hizmetler
                .Where(h => model.SeciliHizmetIdler.Contains(h.Id) && h.KlinikId == model.KlinikId)
                .ToListAsync();

            foreach (var hizmet in seciliHizmetler)
            {
                mevcut.VerebildigiHizmetler.Add(hizmet);
            }

            // Müsaitlik saatlerini güncelle
            _context.HekimMusaitlikleri.RemoveRange(mevcut.MusaitlikSaatleri);
            foreach (var gun in model.CalismaSaatleri.Where(g => g.CalisiyorMu))
            {
                mevcut.MusaitlikSaatleri.Add(new HekimMusaitlik
                {
                    Gun = gun.Gun,
                    BaslangicSaati = gun.BaslangicSaati,
                    BitisSaati = gun.BitisSaati
                });
            }

            await _context.SaveChangesAsync();
            return (true, "Veteriner hekim bilgileri güncellendi.");
        }

        public async Task<(bool Basarili, string Mesaj)> VeterinerSilAsync(int id)
        {
            var veteriner = await _context.VeterinerHekimler
                .Include(v => v.AppUser)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (veteriner == null)
            {
                return (false, "Veteriner hekim bulunamadı.");
            }

            var randevusuVarMi = await _context.Randevular.AnyAsync(r => r.VeterinerHekimId == id);
            if (randevusuVarMi)
            {
                return (false, "Bu veteriner hekime ait randevu kayıtları bulunduğu için silinemez.");
            }

            var bagliKullanici = veteriner.AppUser;

            var sahipOlunanKlinikler = await _context.Klinikler
                .Where(k => k.SahipUserId == veteriner.AppUserId)
                .ToListAsync();
            foreach (var klinik in sahipOlunanKlinikler)
            {
                klinik.SahipUserId = null;
            }

            _context.VeterinerHekimler.Remove(veteriner);
            await _context.SaveChangesAsync();

            if (bagliKullanici != null)
            {
                await _userManager.RemoveFromRoleAsync(bagliKullanici, "Veteriner");
                if (!await _userManager.IsInRoleAsync(bagliKullanici, "Uye"))
                {
                    await _userManager.AddToRoleAsync(bagliKullanici, "Uye");
                }
                await _userManager.UpdateSecurityStampAsync(bagliKullanici); // açık oturum yenilensin
            }

            return (true, "Veteriner hekim kaydı silindi; kullanıcı hesabı üye olarak korundu.");
        }

        private static (bool Gecerli, string HataMesaji) MusaitlikSaatleriniDogrula(
            List<GunlukMusaitlikItem> saatler, Klinik klinik) // İş kuralı: Hekim müsaitlik saatleri klinik çalışma saatleri dışında olamaz. Bu metot, verilen müsaitlik saatlerini kontrol eder ve geçerli olup olmadığını döner.
        {
            foreach (var gun in saatler.Where(g => g.CalisiyorMu))
            {
                if (gun.BaslangicSaati >= gun.BitisSaati)
                {
                    return (false, $"{gun.GunAdi}: Başlangıç saati bitiş saatinden önce olmalıdır.");
                }

                if (gun.BaslangicSaati < klinik.AcilisSaati || gun.BitisSaati > klinik.KapanisSaati)
                {
                    return (false,
                        $"{gun.GunAdi}: Çalışma saatleri kliniğin açılış ({klinik.AcilisSaati:HH\\:mm}) ve kapanış ({klinik.KapanisSaati:HH\\:mm}) saatleri dışında olamaz.");
                }
            }

            return (true, string.Empty); // Tüm kontroller geçildiyse, müsaitlik saatleri geçerlidir.
        }

        // ==================== KLİNİK DAVET İŞLEMLERİ ====================

        public async Task<(bool Basarili, string Mesaj, string? Token)> KlinikDavetOlusturAsync(
            int klinikId, string davetEdenUserId, KlinikDavetOlusturViewModel model)
        {
            var klinik = await _context.Klinikler.FindAsync(klinikId);
            if (klinik == null)
            {
                return (false, "Klinik bulunamadı.", null);
            }

            var saatKontrol = MusaitlikSaatleriniDogrula(model.CalismaSaatleri, klinik);
            if (!saatKontrol.Gecerli)
            {
                return (false, saatKontrol.HataMesaji, null);
            }

            string temizEmail = model.DavetEdilenEmail.Trim();

            // Bu e-posta zaten bir klinikte veteriner hekim mi?
            var mevcutKullanici = await _userManager.FindByEmailAsync(temizEmail);
            if (mevcutKullanici != null)
            {
                bool zatenHekimMi = await _context.VeterinerHekimler
                    .AnyAsync(v => v.AppUserId == mevcutKullanici.Id);
                if (zatenHekimMi)
                {
                    return (false, "Bu e-posta adresi sistemde zaten bir klinikte veteriner hekim olarak kayıtlı.", null);
                }
            }

            // Aynı e-posta için bu klinikte zaten bekleyen aktif davet var mı?
            bool bekleyenDavetVarMi = await _context.KlinikDavetler.AnyAsync(d =>
                d.KlinikId == klinikId &&
                d.Durum == DavetDurumu.Bekliyor &&
                d.SonGecerlilikTarihiUtc > DateTime.UtcNow &&
                d.DavetEdilenEmail.ToLower() == temizEmail.ToLower());

            if (bekleyenDavetVarMi)
            {
                return (false, "Bu e-posta adresine gönderilmiş ve onay bekleyen aktif bir davet zaten mevcut.", null);
            }

            var gecerliHizmetIdler = await _context.Hizmetler
                .Where(h => model.SeciliHizmetIdler.Contains(h.Id) && h.KlinikId == klinikId)
                .Select(h => h.Id)
                .ToListAsync();

            var davet = new KlinikDavet
            {
                Token = Guid.NewGuid().ToString("N"),
                KlinikId = klinikId,
                DavetEdilenEmail = temizEmail,
                UzmanlikAlani = model.UzmanlikAlani.Trim(),
                SeciliHizmetIdlerJson = JsonSerializer.Serialize(gecerliHizmetIdler),
                CalismaSaatleriJson = JsonSerializer.Serialize(model.CalismaSaatleri),
                Durum = DavetDurumu.Bekliyor,
                OlusturulmaTarihiUtc = DateTime.UtcNow,
                SonGecerlilikTarihiUtc = DateTime.UtcNow.AddDays(7),
                DavetEdenUserId = davetEdenUserId
            };

            _context.KlinikDavetler.Add(davet);
            await _context.SaveChangesAsync();

            return (true, "Veteriner hekim daveti oluşturuldu. Aşağıdaki davet bağlantısını hekimle paylaşabilirsiniz.", davet.Token);
        }

        public async Task<List<KlinikDavet>> KliniginBekleyenDavetleriniGetirAsync(int klinikId)
        {
            return await _context.KlinikDavetler
                .Where(d => d.KlinikId == klinikId &&
                            d.Durum == DavetDurumu.Bekliyor &&
                            d.SonGecerlilikTarihiUtc > DateTime.UtcNow)
                .OrderByDescending(d => d.OlusturulmaTarihiUtc)
                .ToListAsync();
        }

        public async Task<(bool Basarili, string Mesaj)> KlinikDavetIptalEtAsync(int davetId, int klinikId)
        {
            var davet = await _context.KlinikDavetler
                .FirstOrDefaultAsync(d => d.Id == davetId && d.KlinikId == klinikId);

            if (davet == null)
            {
                return (false, "Davet kaydı bulunamadı.");
            }

            if (davet.Durum != DavetDurumu.Bekliyor)
            {
                return (false, "Yalnızca bekleyen davetler iptal edilebilir.");
            }

            davet.Durum = DavetDurumu.IptalEdildi;
            await _context.SaveChangesAsync();
            return (true, "Davet iptal edildi.");
        }

        public async Task<DavetOnayViewModel?> DavetDetayGetirAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return null;
            }

            var davet = await _context.KlinikDavetler
                .AsNoTracking()
                .Include(d => d.Klinik)
                .FirstOrDefaultAsync(d =>
                    d.Token == token &&
                    d.Durum == DavetDurumu.Bekliyor &&
                    d.SonGecerlilikTarihiUtc > DateTime.UtcNow);

            if (davet == null || davet.Klinik == null)
            {
                return null;
            }

            var hizmetIdler = JsonSerializer.Deserialize<List<int>>(davet.SeciliHizmetIdlerJson) ?? new();
            var hizmetAdlari = await _context.Hizmetler
                .Where(h => hizmetIdler.Contains(h.Id) && h.KlinikId == davet.KlinikId)
                .Select(h => h.Ad)
                .ToListAsync();

            return new DavetOnayViewModel
            {
                Token = davet.Token,
                KlinikAdi = davet.Klinik.Ad,
                KlinikAdres = davet.Klinik.Adres,
                DavetEdilenEmail = davet.DavetEdilenEmail,
                UzmanlikAlani = davet.UzmanlikAlani,
                SonGecerlilikTarihiUtc = davet.SonGecerlilikTarihiUtc,
                HizmetAdlari = hizmetAdlari
            };
        }

        public async Task<List<KlinikDavet>> KullanicininBekleyenDavetleriniGetirAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return new();
            }

            string aranan = email.Trim().ToLower();
            return await _context.KlinikDavetler
                .AsNoTracking()
                .Include(d => d.Klinik)
                .Where(d => d.Durum == DavetDurumu.Bekliyor &&
                            d.SonGecerlilikTarihiUtc > DateTime.UtcNow &&
                            d.DavetEdilenEmail.ToLower() == aranan)
                .OrderByDescending(d => d.OlusturulmaTarihiUtc)
                .ToListAsync();
        }

        public async Task<(bool Basarili, string Mesaj)> DavetKabulEtAsync(string token, string userId)
        {
            var davet = await _context.KlinikDavetler
                .Include(d => d.Klinik)
                .FirstOrDefaultAsync(d => d.Token == token);

            if (davet == null || davet.Klinik == null)
            {
                return (false, "Geçersiz davet bağlantısı.");
            }

            if (davet.Durum != DavetDurumu.Bekliyor || davet.SonGecerlilikTarihiUtc <= DateTime.UtcNow)
            {
                return (false, "Bu davetin süresi dolmuş veya daha önce kullanılmış.");
            }

            var kullanici = await _userManager.FindByIdAsync(userId);
            if (kullanici == null)
            {
                return (false, "Kullanıcı hesabı bulunamadı.");
            }

            // Güvenlik Kontrolü: Davet yalnızca davet edilen e-posta adresine sahip hesapla kabul edilebilir
            if (!string.Equals(kullanici.Email?.Trim(), davet.DavetEdilenEmail.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return (false, $"Bu davet '{davet.DavetEdilenEmail}' adresi için oluşturulmuştur. Lütfen ilgili hesapla giriş yapın veya kayıt olun.");
            }

            bool zatenHekimMi = await _context.VeterinerHekimler.AnyAsync(v => v.AppUserId == kullanici.Id);
            if (zatenHekimMi)
            {
                return (false, "Hesabınız zaten bir klinikte veteriner hekim olarak tanımlı.");
            }

            // 1. Kullanıcıya Veteriner rolünü ata
            if (!await _userManager.IsInRoleAsync(kullanici, "Veteriner"))
            {
                await _userManager.AddToRoleAsync(kullanici, "Veteriner");
            }

            // 2. Hizmetleri ve çalışma saatlerini JSON'dan çöz
            var hizmetIdler = JsonSerializer.Deserialize<List<int>>(davet.SeciliHizmetIdlerJson) ?? new();
            var seciliHizmetler = await _context.Hizmetler
                .Where(h => hizmetIdler.Contains(h.Id) && h.KlinikId == davet.KlinikId)
                .ToListAsync();

            var calismaSaatleri = JsonSerializer.Deserialize<List<GunlukMusaitlikItem>>(davet.CalismaSaatleriJson) ?? new();

            // 3. Hekimin kendi Ad ve Soyad bilgisiyle VeterinerHekim kaydını oluştur
            var veteriner = new VeterinerHekim
            {
                Ad = kullanici.Ad,
                Soyad = kullanici.Soyad,
                UzmanlikAlani = davet.UzmanlikAlani,
                AppUserId = kullanici.Id,
                KlinikId = davet.KlinikId,
                VerebildigiHizmetler = seciliHizmetler
            };

            foreach (var gun in calismaSaatleri.Where(g => g.CalisiyorMu))
            {
                veteriner.MusaitlikSaatleri.Add(new HekimMusaitlik
                {
                    Gun = gun.Gun,
                    BaslangicSaati = gun.BaslangicSaati,
                    BitisSaati = gun.BitisSaati
                });
            }

            _context.VeterinerHekimler.Add(veteriner);
            davet.Durum = DavetDurumu.KabulEdildi;

            await _context.SaveChangesAsync();
            return (true, $"Tebrikler! {davet.Klinik.Ad} kliniğine veteriner hekim olarak katıldınız.");
        }
    }
}