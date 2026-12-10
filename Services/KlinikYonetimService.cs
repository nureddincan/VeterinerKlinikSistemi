using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Data;
using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Models.ViewModels;
using System.Text.Json;

namespace VeterinerKlinikSistemi.Services
{
    // Klinik, hizmet, hekim ve davet işlemleri
    public class KlinikYonetimService : IKlinikYonetimService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public KlinikYonetimService(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


        // Klinik işlemleri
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

            _context.Klinikler.Add(klinik);
            await _context.SaveChangesAsync();
            return (true, "Klinik başarıyla eklendi.");
        }

        public async Task<(bool Basarili, string Mesaj)> KlinikGuncelleAsync(Klinik klinik)
        {
            if (klinik.AcilisSaati >= klinik.KapanisSaati)
            {
                return (false, "Açılış saati kapanış saatinden önce olmalıdır.");
            }

            // Mevcut kayıt bulunup alanları güncellenir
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

            // Hizmeti veya hekimi olan klinik silinmez
            if (klinik.Hizmetler.Any() || klinik.VeterinerHekimler.Any())
            {
                return (false, "Bu kliniğe bağlı hizmet veya veteriner hekim kayıtları olduğu için silinemez.");
            }

            _context.Klinikler.Remove(klinik);
            await _context.SaveChangesAsync();
            return (true, "Klinik silindi.");
        }


        // Hizmet işlemleri
        public async Task<List<Hizmet>> TumHizmetleriGetirAsync(int? klinikId = null)
        {
            var sorgu = _context.Hizmetler
                .Include(h => h.Klinik)
                .AsQueryable();

            if (klinikId.HasValue)
            {
                sorgu = sorgu.Where(h => h.KlinikId == klinikId.Value);
            }

            return await sorgu.OrderBy(h => h.Klinik!.Ad).ThenBy(h => h.Ad).ToListAsync();
        }

        public async Task<Hizmet?> HizmetGetirAsync(int id)
        {
            return await _context.Hizmetler
                .Include(h => h.Klinik)
                .FirstOrDefaultAsync(h => h.Id == id);
        }

        public async Task<(bool Basarili, string Mesaj)> HizmetEkleAsync(Hizmet hizmet)
        {
            var klinikVarMi = await _context.Klinikler.AnyAsync(k => k.Id == hizmet.KlinikId);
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

            // Randevularda kullanılmış hizmet silinmez
            var randevudaKullanildiMi = await _context.Randevular.AnyAsync(r => r.HizmetId == id);
            if (randevudaKullanildiMi)
            {
                return (false, "Bu hizmete ait randevu kayıtları bulunduğu için silinemez.");
            }

            _context.Hizmetler.Remove(hizmet);
            await _context.SaveChangesAsync();
            return (true, "Hizmet silindi.");
        }


        // Veteriner işlemleri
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

            return await sorgu.OrderBy(v => v.Ad).ThenBy(v => v.Soyad).ToListAsync();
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

            var saatKontrol = MusaitlikSaatleriniDogrula(model.CalismaSaatleri, klinik);
            if (!saatKontrol.Gecerli)
            {
                return (false, saatKontrol.HataMesaji);
            }

            // Bu e-postayla hesap varsa o kullanılır, yoksa yeni hesap açılır
            var temizEmail = model.Email.Trim();
            var kullanici = await _userManager.FindByEmailAsync(temizEmail);

            if (kullanici != null)
            {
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

            // Sahibi olmayan klinikte ilk hekim sahip olur
            if (string.IsNullOrEmpty(klinik.SahipUserId))
            {
                klinik.SahipUserId = kullanici.Id;
            }

            // Yalnızca bu kliniğin hizmetleri seçilebilir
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

            // Hizmetler ve çalışma saatleri silinip yeniden yazılır
            mevcut.VerebildigiHizmetler.Clear();
            var seciliHizmetler = await _context.Hizmetler
                .Where(h => model.SeciliHizmetIdler.Contains(h.Id) && h.KlinikId == model.KlinikId)
                .ToListAsync();

            foreach (var hizmet in seciliHizmetler)
            {
                mevcut.VerebildigiHizmetler.Add(hizmet);
            }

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

            // Randevu geçmişi olan hekim silinmez
            var randevusuVarMi = await _context.Randevular.AnyAsync(r => r.VeterinerHekimId == id);
            if (randevusuVarMi)
            {
                return (false, "Bu veteriner hekime ait randevu kayıtları bulunduğu için silinemez.");
            }

            var bagliKullanici = veteriner.AppUser;

            // Silinen hekim klinik sahibiyse klinik sahipsiz kalır
            var sahipOlunanKlinikler = await _context.Klinikler
                .Where(k => k.SahipUserId == veteriner.AppUserId)
                .ToListAsync();
            foreach (var klinik in sahipOlunanKlinikler)
            {
                klinik.SahipUserId = null;
            }

            _context.VeterinerHekimler.Remove(veteriner);
            await _context.SaveChangesAsync();

            // Hesap silinmez, rolü üyeye döner
            if (bagliKullanici != null)
            {
                await _userManager.RemoveFromRoleAsync(bagliKullanici, "Veteriner");
                if (!await _userManager.IsInRoleAsync(bagliKullanici, "Uye"))
                {
                    await _userManager.AddToRoleAsync(bagliKullanici, "Uye");
                }
                // Açık oturumdaki eski rol geçersiz olsun
                await _userManager.UpdateSecurityStampAsync(bagliKullanici);
            }

            return (true, "Veteriner hekim kaydı silindi; kullanıcı hesabı üye olarak korundu.");
        }

        // Çalışma saati kliniğin açık olduğu saatlerde olmalı
        private static (bool Gecerli, string HataMesaji) MusaitlikSaatleriniDogrula(
            List<GunlukMusaitlikItem> saatler, Klinik klinik)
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

            return (true, string.Empty);
        }


        // Davet sistemi: hekim daveti kabul edince eklenir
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

            // Aynı e-postaya ikinci bekleyen davet açılmaz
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

        // Süresi geçmiş veya kullanılmış davet gösterilmez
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

        // Davet kabul edilince hekim profili oluşturulur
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

            // Davet başkasının hesabıyla kabul edilemez
            if (!string.Equals(kullanici.Email?.Trim(), davet.DavetEdilenEmail.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return (false, $"Bu davet '{davet.DavetEdilenEmail}' adresi için oluşturulmuştur. Lütfen ilgili hesapla giriş yapın veya kayıt olun.");
            }

            bool zatenHekimMi = await _context.VeterinerHekimler.AnyAsync(v => v.AppUserId == kullanici.Id);
            if (zatenHekimMi)
            {
                return (false, "Hesabınız zaten bir klinikte veteriner hekim olarak tanımlı.");
            }

            if (!await _userManager.IsInRoleAsync(kullanici, "Veteriner"))
            {
                await _userManager.AddToRoleAsync(kullanici, "Veteriner");
            }

            // Davette JSON olarak saklanan seçimler geri okunur
            var hizmetIdler = JsonSerializer.Deserialize<List<int>>(davet.SeciliHizmetIdlerJson) ?? new();
            var seciliHizmetler = await _context.Hizmetler
                .Where(h => hizmetIdler.Contains(h.Id) && h.KlinikId == davet.KlinikId)
                .ToListAsync();

            var calismaSaatleri = JsonSerializer.Deserialize<List<GunlukMusaitlikItem>>(davet.CalismaSaatleriJson) ?? new();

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