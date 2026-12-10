using Microsoft.EntityFrameworkCore;
using Npgsql;
using VeterinerKlinikSistemi.Data;
using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Models.ViewModels;

namespace VeterinerKlinikSistemi.Services
{
    public class RandevuService : IRandevuService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHayvanService _hayvanService;
        private static readonly TimeSpan TurkiyeUtcFarki = TimeSpan.FromHours(3);
        private const string CakismaMesaji = "Seçilen saat aralığı artık müsait değil. Lütfen başka bir saat seçin.";

        public RandevuService(ApplicationDbContext context, IHayvanService hayvanService)
        {
            _context = context;
            _hayvanService = hayvanService;
        }

        // PostgreSQL timestamptz uyumu için Türkiye yerel zamanını UTC'ye çevirir
        private static DateTime YerelZamaniUtcYap(DateOnly tarih, TimeOnly saat)
        {
            var yerel = tarih.ToDateTime(saat);
            var utc = yerel - TurkiyeUtcFarki;
            return DateTime.SpecifyKind(utc, DateTimeKind.Utc);
        }

        private static DateTime SuAnTurkiyeYerel() => DateTime.UtcNow + TurkiyeUtcFarki;

        public async Task<List<Hizmet>> KliniginHizmetleriniGetirAsync(int klinikId)
        {
            return await _context.Hizmetler
                .Where(h => h.KlinikId == klinikId)
                .OrderBy(h => h.Ad)
                .ToListAsync();
        }

        public async Task<List<VeterinerHekim>> HizmetiVerenHekimleriGetirAsync(int klinikId, int hizmetId)
        {
            return await _context.VeterinerHekimler
                .Where(v => v.KlinikId == klinikId && v.VerebildigiHizmetler.Any(h => h.Id == hizmetId))
                .OrderBy(v => v.Ad)
                .ThenBy(v => v.Soyad)
                .ToListAsync();
        }

        private async Task<(bool HizmetiVeriyor, ICollection<HekimMusaitlik> MusaitlikSaatleri)?>
            HekiminHizmetVeMesaiBilgileriniGetirAsync(int hekimId, int klinikId, int hizmetId)
        {
            var hekim = await _context.VeterinerHekimler
                .AsNoTracking()
                .Where(v => v.Id == hekimId && v.KlinikId == klinikId)
                .Select(v => new
                {
                    HizmetiVeriyor = v.VerebildigiHizmetler.Any(h => h.Id == hizmetId),
                    v.MusaitlikSaatleri
                })
                .FirstOrDefaultAsync();

            return hekim == null ? null : (hekim.HizmetiVeriyor, hekim.MusaitlikSaatleri);
        }

        public async Task<UygunSaatSonucu> UygunSaatleriHesaplaAsync(
            int veterinerHekimId, int hizmetId, DateOnly tarih, int? haricRandevuId = null)
        {
            var hizmet = await _context.Hizmetler.FindAsync(hizmetId);
            if (hizmet == null)
            {
                return new(false, "Seçilen hizmet bulunamadı.", new(), HataTuru.Bulunamadi);
            }

            var hekim = await HekiminHizmetVeMesaiBilgileriniGetirAsync(veterinerHekimId, hizmet.KlinikId, hizmetId);

            if (hekim == null)
            {
                return new(false, "Seçilen veteriner hekim bulunamadı.", new(), HataTuru.Bulunamadi);
            }

            if (!hekim.Value.HizmetiVeriyor)
            {
                return new(false, "Seçilen veteriner hekim bu hizmeti vermemektedir.", new(), HataTuru.GecersizIstek);
            }

            // İlgili gün için hekimin çalışma saatini bul
            var gunlukMesai = hekim.Value.MusaitlikSaatleri.FirstOrDefault(m => m.Gun == tarih.DayOfWeek);
            if (gunlukMesai == null)
            {
                return new(false, "Veteriner hekim seçilen günde çalışmamaktadır.", new());
            }

            // O güne ait aktif (Bekliyor veya Onaylandi) randevuları tek sorguda çek
            var gunBaslangicUtc = YerelZamaniUtcYap(tarih, TimeOnly.MinValue);
            var gunBitisUtc = YerelZamaniUtcYap(tarih.AddDays(1), TimeOnly.MinValue);

            var aktifRandevular = await _context.Randevular
                .Where(r => r.VeterinerHekimId == veterinerHekimId
                            && (r.Durum == RandevuDurumu.Bekliyor || r.Durum == RandevuDurumu.Onaylandi)
                            && r.RandevuBaslangic < gunBitisUtc
                            && r.RandevuBitis > gunBaslangicUtc
                            && (haricRandevuId == null || r.Id != haricRandevuId.Value)) // Düzenlenen randevunun kendi saati dolu sayılmaz
                .Select(r => new { r.RandevuBaslangic, r.RandevuBitis })
                .ToListAsync();

            var slotListesi = new List<UygunSaatSlotDto>();
            var suAnYerel = SuAnTurkiyeYerel();
            var islemSuresi = TimeSpan.FromMinutes(hizmet.SureDakika);
            var adimSuresi = TimeSpan.FromMinutes(15); // 15 dakikalık başlangıç periyotları

            var adayBaslangic = gunlukMesai.BaslangicSaati;

            // Mesai bitişini aşmayacak tüm başlangıç adaylarını tara
            while (adayBaslangic.ToTimeSpan() + islemSuresi <= gunlukMesai.BitisSaati.ToTimeSpan())
            {
                var adayBitis = TimeOnly.FromTimeSpan(adayBaslangic.ToTimeSpan() + islemSuresi);
                var adayBaslangicYerel = tarih.ToDateTime(adayBaslangic);

                // Geçmiş saat kontrolü
                bool gecmisMi = adayBaslangicYerel <= suAnYerel;

                // Çakışma kontrolü: YeniBaslangic < MevcutBitis && YeniBitis > MevcutBaslangic
                var adayBaslangicUtc = YerelZamaniUtcYap(tarih, adayBaslangic);
                var adayBitisUtc = YerelZamaniUtcYap(tarih, adayBitis);

                bool cakismaVarMi = aktifRandevular.Any(r =>
                    adayBaslangicUtc < r.RandevuBitis && adayBitisUtc > r.RandevuBaslangic);

                slotListesi.Add(new UygunSaatSlotDto
                {
                    Baslangic = adayBaslangic.ToString("HH:mm"),
                    Bitis = adayBitis.ToString("HH:mm"),
                    MusaitMi = !gecmisMi && !cakismaVarMi
                });

                adayBaslangic = TimeOnly.FromTimeSpan(adayBaslangic.ToTimeSpan() + adimSuresi);
            }

            if (!slotListesi.Any(s => s.MusaitMi))
            {
                return new(false, "Seçilen tarihte bu işlem süresi için uygun boş saat kalmamıştır.", slotListesi);
            }

            return new(true, "Uygun saatler listelendi.", slotListesi);
        }

        public async Task<List<Randevu>> UyeninRandevulariniGetirAsync(string sahipId)
        {
            return await _context.Randevular
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Hizmet)
                    .ThenInclude(h => h!.Klinik)
                .Include(r => r.VeterinerHekim)
                .Where(r => r.EvcilHayvan!.SahipId == sahipId)
                .OrderByDescending(r => r.RandevuBaslangic)
                .ToListAsync();
        }

        public async Task<IslemSonucu> RandevuOlusturAsync(RandevuOlusturViewModel model, string sahipId)
        {
            var kontrol = await RandevuKurallariniDogrulaAsync(model, sahipId, haricRandevuId: null);
            if (!kontrol.Basarili)
            {
                return new(false, kontrol.Mesaj, kontrol.Tur);
            }

            // 6. Snapshot (Fiyat & Süre Sabitleme) ile Randevuyu Kaydet
            var yeniRandevu = new Randevu
            {
                EvcilHayvanId = model.EvcilHayvanId,
                HizmetId = model.HizmetId,
                VeterinerHekimId = model.VeterinerHekimId,
                RandevuBaslangic = kontrol.BaslangicUtc,
                RandevuBitis = kontrol.BitisUtc,
                Durum = RandevuDurumu.Bekliyor,
                Ucret = kontrol.Hizmet!.Ucret,
                SureDakika = kontrol.Hizmet.SureDakika
            };

            _context.Randevular.Add(yeniRandevu);
            if (!await RandevuyuKaydetAsync(yeniRandevu))
            {
                return new(false, CakismaMesaji, HataTuru.Cakisma);
            }

            return new(true, "Randevu talebiniz oluşturuldu. Veteriner hekim onayı bekleniyor.");
        }

        // Üyenin düzenleyebileceği randevuyu form modeline çevirir.
        // IDOR Koruması: Randevu yalnızca kendi hayvanına aitse döner. Yalnızca ileri tarihli Bekliyor/Onaylandi randevular düzenlenebilir.
        public async Task<(RandevuDuzenleViewModel? Model, string Mesaj)> UyeRandevuDuzenleModeliGetirAsync(
            int randevuId, string sahipId)
        {
            var randevu = await _context.Randevular
                .AsNoTracking()
                .Include(r => r.Hizmet)
                .FirstOrDefaultAsync(r => r.Id == randevuId && r.EvcilHayvan!.SahipId == sahipId);

            if (randevu == null || randevu.Hizmet == null)
            {
                return (null, "Randevu bulunamadı veya bu işlem için yetkiniz yok.");
            }

            var duzenlenebilirMi = DuzenlenebilirMi(randevu);
            if (!duzenlenebilirMi.Basarili)
            {
                return (null, duzenlenebilirMi.Mesaj);
            }

            var yerelBaslangic = randevu.RandevuBaslangic + TurkiyeUtcFarki;
            return (new RandevuDuzenleViewModel
            {
                Id = randevu.Id,
                EvcilHayvanId = randevu.EvcilHayvanId,
                KlinikId = randevu.Hizmet.KlinikId,
                HizmetId = randevu.HizmetId,
                VeterinerHekimId = randevu.VeterinerHekimId,
                Tarih = DateOnly.FromDateTime(yerelBaslangic),
                BaslangicSaati = TimeOnly.FromDateTime(yerelBaslangic)
            }, string.Empty);
        }

        // Üye randevusunu günceller. Tüm iş kuralları (sahiplik, hizmet-hekim eşleşmesi, mesai, çakışma) yeniden
        // uygulanır; güncellenen randevu tekrar "Bekliyor" durumuna düşer ve hekim onayı gerekir.
        public async Task<(bool Basarili, string Mesaj)> UyeRandevuGuncelleAsync(RandevuDuzenleViewModel model, string sahipId)
        {
            var randevu = await _context.Randevular
                .FirstOrDefaultAsync(r => r.Id == model.Id && r.EvcilHayvan!.SahipId == sahipId);

            if (randevu == null)
            {
                return (false, "Randevu bulunamadı veya bu işlem için yetkiniz yok.");
            }

            var duzenlenebilirMi = DuzenlenebilirMi(randevu);
            if (!duzenlenebilirMi.Basarili)
            {
                return duzenlenebilirMi;
            }

            // Çakışma kontrolünde randevunun kendi eski saati hariç tutulur
            var kontrol = await RandevuKurallariniDogrulaAsync(model, sahipId, haricRandevuId: randevu.Id);
            if (!kontrol.Basarili)
            {
                return (false, kontrol.Mesaj);
            }

            randevu.EvcilHayvanId = model.EvcilHayvanId;
            randevu.HizmetId = model.HizmetId;
            randevu.VeterinerHekimId = model.VeterinerHekimId;
            randevu.RandevuBaslangic = kontrol.BaslangicUtc;
            randevu.RandevuBitis = kontrol.BitisUtc;
            randevu.Ucret = kontrol.Hizmet!.Ucret;           // Hizmet değişmiş olabilir: ücret ve süre yeniden sabitlenir
            randevu.SureDakika = kontrol.Hizmet.SureDakika;
            randevu.Durum = RandevuDurumu.Bekliyor;          // Değişiklik sonrası yeniden hekim onayı gerekir

            if (!await RandevuyuKaydetAsync(randevu))
            {
                return (false, CakismaMesaji);
            }

            return (true, "Randevunuz güncellendi. Veteriner hekimin yeniden onayı bekleniyor.");
        }

        private async Task<bool> RandevuyuKaydetAsync(Randevu randevu)
        {
            try
            {
                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException ex) when (ex.InnerException is PostgresException
                { SqlState: PostgresErrorCodes.DeadlockDetected })
                {
                    // PostgreSQL'in geri aldığı eşzamanlı yazmayı bir kez yeniden dene.
                    await _context.SaveChangesAsync();
                }

                return true;
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException
            { SqlState: PostgresErrorCodes.ExclusionViolation, ConstraintName: Randevu.CakismaKisitiAdi })
            {
                _context.Entry(randevu).State = EntityState.Detached;
                return false;
            }
        }

        private static (bool Basarili, string Mesaj) DuzenlenebilirMi(Randevu randevu)
        {
            if (randevu.Durum != RandevuDurumu.Bekliyor && randevu.Durum != RandevuDurumu.Onaylandi)
            {
                return (false, "Yalnızca bekleyen veya onaylanmış randevular düzenlenebilir.");
            }

            if (randevu.RandevuBaslangic <= DateTime.UtcNow)
            {
                return (false, "Saati geçmiş randevular düzenlenemez.");
            }

            return (true, string.Empty);
        }

        // Randevu oluşturma ve düzenlemede ortak kullanılan iş kuralları (kurallar tek yerde yazılır).
        // haricRandevuId: Düzenleme sırasında randevunun kendisiyle çakışma sayılmaması için.
        private async Task<(bool Basarili, string Mesaj, Hizmet? Hizmet, DateTime BaslangicUtc, DateTime BitisUtc, HataTuru Tur)>
            RandevuKurallariniDogrulaAsync(RandevuOlusturViewModel model, string sahipId, int? haricRandevuId)
        {
            // 1. IDOR Koruması: Evcil hayvan üyeye mi ait?
            var hayvanSahibiMi = await _context.EvcilHayvanlar
                .AnyAsync(h => h.Id == model.EvcilHayvanId && h.SahipId == sahipId);

            if (!hayvanSahibiMi)
            {
                return Hata("Seçilen evcil hayvan size ait değil veya bulunamadı.");
            }

            // 2. Hizmet ve Hekim uzmanlık eşleşmesi kontrolü
            var hizmet = await _context.Hizmetler
                .FirstOrDefaultAsync(h => h.Id == model.HizmetId && h.KlinikId == model.KlinikId);

            if (hizmet == null)
            {
                return Hata("Seçilen hizmet bu klinikte bulunmuyor.");
            }

            var hekim = await HekiminHizmetVeMesaiBilgileriniGetirAsync(
                model.VeterinerHekimId, model.KlinikId, model.HizmetId);

            if (hekim == null || !hekim.Value.HizmetiVeriyor)
            {
                return Hata("Seçilen veteriner hekim bu hizmeti vermemektedir.");
            }

            // 3. Süre bazlı bitiş hesabı ve geçmiş zaman kontrolü
            var baslangicYerel = model.Tarih.ToDateTime(model.BaslangicSaati);
            if (baslangicYerel <= SuAnTurkiyeYerel())
            {
                return Hata("Geçmiş bir tarih veya saate randevu oluşturulamaz.");
            }

            var bitisSpan = model.BaslangicSaati.ToTimeSpan() + TimeSpan.FromMinutes(hizmet.SureDakika);
            if (bitisSpan >= TimeSpan.FromDays(1))
            {
                return Hata("Randevu bitiş saati gün sonunu aşamaz.");
            }
            var bitisSaati = TimeOnly.FromTimeSpan(bitisSpan);

            // 4. Hekim haftalık müsaitlik ve mesai taşma kontrolü
            var gunlukMesai = hekim.Value.MusaitlikSaatleri.FirstOrDefault(m => m.Gun == model.Tarih.DayOfWeek);
            if (gunlukMesai == null)
            {
                return Hata("Veteriner hekim seçilen günde hizmet vermemektedir.");
            }

            if (model.BaslangicSaati < gunlukMesai.BaslangicSaati || bitisSaati > gunlukMesai.BitisSaati)
            {
                return Hata(
                    $"Seçilen işlem ({hizmet.SureDakika} dk) hekimin mesai saatleri ({gunlukMesai.BaslangicSaati:HH\\:mm} - {gunlukMesai.BitisSaati:HH\\:mm}) dışına taşmaktadır.");
            }

            // 5. Çakışma (Overlap) Kontrolü
            var baslangicUtc = YerelZamaniUtcYap(model.Tarih, model.BaslangicSaati);
            var bitisUtc = YerelZamaniUtcYap(model.Tarih, bitisSaati);

            bool cakismaVar = await _context.Randevular.AnyAsync(r =>
                r.VeterinerHekimId == model.VeterinerHekimId &&
                (r.Durum == RandevuDurumu.Bekliyor || r.Durum == RandevuDurumu.Onaylandi) &&
                baslangicUtc < r.RandevuBitis &&
                bitisUtc > r.RandevuBaslangic &&
                (haricRandevuId == null || r.Id != haricRandevuId.Value));

            if (cakismaVar)
            {
                return Hata(CakismaMesaji, HataTuru.Cakisma);
            }

            return (true, string.Empty, hizmet, baslangicUtc, bitisUtc, HataTuru.Yok);

            static (bool, string, Hizmet?, DateTime, DateTime, HataTuru) Hata(string mesaj, HataTuru tur = HataTuru.GecersizIstek)
                => (false, mesaj, null, default, default, tur);
        }

        public async Task<(bool Basarili, string Mesaj)> UyeRandevuIptalEtAsync(int randevuId, string sahipId)
        {
            var randevu = await _context.Randevular
                .Include(r => r.EvcilHayvan)
                .FirstOrDefaultAsync(r => r.Id == randevuId && r.EvcilHayvan!.SahipId == sahipId);

            if (randevu == null)
            {
                return (false, "Randevu bulunamadı veya bu işlem için yetkiniz yok.");
            }

            if (randevu.Durum != RandevuDurumu.Bekliyor && randevu.Durum != RandevuDurumu.Onaylandi)
            {
                return (false, "Yalnızca bekleyen veya onaylanmış randevular iptal edilebilir.");
            }

            if (randevu.RandevuBaslangic <= DateTime.UtcNow)
            {
                return (false, "Saati geçmiş randevular iptal edilemez.");
            }

            randevu.Durum = RandevuDurumu.IptalEdildi;
            await _context.SaveChangesAsync();
            return (true, "Randevunuz iptal edildi.");
        }

        // ==================== VETERİNER HEKİM PANELİ İŞLEMLERİ ====================

        public async Task<List<VeterinerRandevuListeItemViewModel>> HekiminRandevulariniGetirAsync(
            string appUserId, RandevuDurumu? durumFiltresi = null)
        {
            var hekim = await _context.VeterinerHekimler
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.AppUserId == appUserId);

            if (hekim == null)
            {
                return new();
            }

            var sorgu = _context.Randevular
                .AsNoTracking()
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Hizmet)
                .Where(r => r.VeterinerHekimId == hekim.Id);

            if (durumFiltresi.HasValue)
            {
                sorgu = sorgu.Where(r => r.Durum == durumFiltresi.Value);
            }

            var liste = await (
                from r in sorgu
                join u in _context.Users on r.EvcilHayvan!.SahipId equals u.Id
                orderby r.RandevuBaslangic descending
                select new VeterinerRandevuListeItemViewModel
                {
                    RandevuId = r.Id,
                    RandevuBaslangicUtc = r.RandevuBaslangic,
                    RandevuBitisUtc = r.RandevuBitis,
                    SureDakika = r.SureDakika,
                    Ucret = r.Ucret,
                    Durum = r.Durum,
                    MuayeneNotu = r.MuayeneNotu,
                    EvcilHayvanId = r.EvcilHayvanId,
                    HayvanAdi = r.EvcilHayvan!.Ad,
                    HayvanTurIrk = $"{r.EvcilHayvan.Tur} / {r.EvcilHayvan.Irk}",
                    SahipAdSoyad = $"{u.Ad} {u.Soyad}",
                    SahipEmail = u.Email ?? string.Empty,
                    SahipTelefon = u.PhoneNumber,
                    HizmetAdi = r.Hizmet!.Ad
                }
            ).ToListAsync();

            return liste;
        }

        public async Task<VeterinerRandevuDetayViewModel?> HekimRandevuDetayGetirAsync(int randevuId, string appUserId)
        {
            // IDOR Koruması: Randevu yalnızca giriş yapan hekimin kendisine aitse döner
            var randevu = await _context.Randevular
                .AsNoTracking()
                .Include(r => r.VeterinerHekim)
                .Include(r => r.Hizmet)
                    .ThenInclude(h => h!.Klinik)
                .Include(r => r.EvcilHayvan)
                    .ThenInclude(eh => eh!.AsiKayitlari)
                .FirstOrDefaultAsync(r => r.Id == randevuId && r.VeterinerHekim!.AppUserId == appUserId);

            if (randevu == null || randevu.EvcilHayvan == null)
            {
                return null;
            }

            var sahip = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == randevu.EvcilHayvan.SahipId);

            return new VeterinerRandevuDetayViewModel
            {
                RandevuId = randevu.Id,
                RandevuBaslangicUtc = randevu.RandevuBaslangic,
                RandevuBitisUtc = randevu.RandevuBitis,
                SureDakika = randevu.SureDakika,
                Ucret = randevu.Ucret,
                Durum = randevu.Durum,
                EvcilHayvanId = randevu.EvcilHayvanId,
                HayvanAdi = randevu.EvcilHayvan.Ad,
                HayvanTur = randevu.EvcilHayvan.Tur,
                HayvanIrk = randevu.EvcilHayvan.Irk,
                DogumTarihi = randevu.EvcilHayvan.DogumTarihi,
                Kilo = randevu.EvcilHayvan.Kilo,
                FotoUrl = randevu.EvcilHayvan.FotoUrl,
                SahipAdSoyad = sahip != null ? $"{sahip.Ad} {sahip.Soyad}" : "-",
                SahipEmail = sahip?.Email ?? "-",
                SahipTelefon = sahip?.PhoneNumber,
                KlinikAdi = randevu.Hizmet?.Klinik?.Ad ?? "-",
                HizmetAdi = randevu.Hizmet?.Ad ?? "-",
                MuayeneNotu = randevu.MuayeneNotu,
                AsiGecmisi = randevu.EvcilHayvan.AsiKayitlari
                    .OrderByDescending(a => a.YapildigiTarih)
                    .ToList(),
                YeniAsiFormu = new AsiKaydiEkleViewModel
                {
                    EvcilHayvanId = randevu.EvcilHayvanId,
                    YapildigiTarih = DateOnly.FromDateTime(SuAnTurkiyeYerel())
                }
            };
        }

        public async Task<(bool Basarili, string Mesaj)> RandevuDurumGuncelleAsync(
            int randevuId, string appUserId, RandevuDurumu yeniDurum)
        {
            // IDOR Koruması: Başka bir hekimin randevusu üzerinde işlem yapılamaz
            var randevu = await _context.Randevular
                .Include(r => r.VeterinerHekim)
                .FirstOrDefaultAsync(r => r.Id == randevuId && r.VeterinerHekim!.AppUserId == appUserId);

            if (randevu == null)
            {
                return (false, "Randevu bulunamadı veya bu randevu üzerinde işlem yetkiniz yok.");
            }

            if (randevu.Durum != RandevuDurumu.Bekliyor)
            {
                return (false, "Yalnızca 'Onay Bekliyor' durumundaki randevular onaylanabilir veya reddedilebilir.");
            }

            if (yeniDurum != RandevuDurumu.Onaylandi && yeniDurum != RandevuDurumu.Reddedildi)
            {
                return (false, "Geçersiz randevu durum geçişi.");
            }

            randevu.Durum = yeniDurum;
            if (!await RandevuyuKaydetAsync(randevu))
            {
                return (false, CakismaMesaji);
            }

            var mesaj = yeniDurum == RandevuDurumu.Onaylandi
                ? "Randevu onaylandı."
                : "Randevu reddedildi ve saat aralığı tekrar müsait hale getirildi.";

            return (true, mesaj);
        }

        public async Task<(bool Basarili, string Mesaj)> MuayeneTamamlaAsync(
            int randevuId, string appUserId, string? muayeneNotu)
        {
            var randevu = await _context.Randevular
                .Include(r => r.VeterinerHekim)
                .FirstOrDefaultAsync(r => r.Id == randevuId && r.VeterinerHekim!.AppUserId == appUserId);

            if (randevu == null)
            {
                return (false, "Randevu bulunamadı veya bu işlem için yetkiniz yok.");
            }

            if (randevu.Durum != RandevuDurumu.Onaylandi && randevu.Durum != RandevuDurumu.Tamamlandi)
            {
                return (false, "Muayene notu girebilmek için önce randevuyu onaylamalısınız.");
            }

            if (string.IsNullOrWhiteSpace(muayeneNotu))
            {
                return (false, "Muayene notu alanı boş bırakılamaz.");
            }

            if (muayeneNotu.Length > 1000)
            {
                return (false, "Muayene notu en fazla 1000 karakter olabilir.");
            }

            if (DateTime.UtcNow < randevu.RandevuBaslangic)
            {
                return (false, "Muayene notu girebilmek için randevunun başlamış olması gerekir.");
            }

            randevu.MuayeneNotu = muayeneNotu.Trim();

            randevu.Durum = RandevuDurumu.Tamamlandi;
            await _context.SaveChangesAsync();

            return (true, "Muayene notu kaydedildi ve randevu tamamlandı olarak işaretlendi.");
        }

        public async Task<(bool Basarili, string Mesaj)> HekimRandevudanAsiEkleAsync(
            int randevuId, string appUserId, AsiKaydiEkleViewModel asiModel)
        {
            // IDOR Koruması: Hekim yalnızca kendi randevusundaki hastaya resmi aşı işleyebilir
            var randevu = await _context.Randevular
                .AsNoTracking()
                .Include(r => r.VeterinerHekim)
                .FirstOrDefaultAsync(r => r.Id == randevuId && r.VeterinerHekim!.AppUserId == appUserId);

            if (randevu == null)
            {
                return (false, "Randevu bulunamadı veya bu hastaya aşı ekleme yetkiniz yok.");
            }

            if (randevu.Durum == RandevuDurumu.Reddedildi || randevu.Durum == RandevuDurumu.IptalEdildi)
            {
                return (false, "İptal edilmiş veya reddedilmiş bir randevu üzerinden aşı kaydı girilemez.");
            }

            asiModel.EvcilHayvanId = randevu.EvcilHayvanId;
            return await _hayvanService.VeterinerAsiKaydiEkleAsync(asiModel);
        }

        // Hekimin düzenleme formu için klinik onaylı aşı kaydını getirir.
        // IDOR Koruması: Randevu hekime ait olmalı ve aşı o randevudaki hastaya ait klinik onaylı bir kayıt olmalı.
        public async Task<AsiKaydiDuzenleViewModel?> HekimAsiDuzenleModeliGetirAsync(
            int randevuId, int asiId, string appUserId)
        {
            var randevu = await _context.Randevular
                .AsNoTracking()
                .Include(r => r.EvcilHayvan)
                .FirstOrDefaultAsync(r => r.Id == randevuId && r.VeterinerHekim!.AppUserId == appUserId);

            if (randevu == null
                || randevu.Durum == RandevuDurumu.Reddedildi
                || randevu.Durum == RandevuDurumu.IptalEdildi)
            {
                return null;
            }

            var asi = await _context.AsiKayitlari
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == asiId
                                          && a.EvcilHayvanId == randevu.EvcilHayvanId
                                          && a.VeterinerOnayliMi);

            if (asi == null)
            {
                return null;
            }

            return new AsiKaydiDuzenleViewModel
            {
                Id = asi.Id,
                RandevuId = randevu.Id,
                EvcilHayvanId = asi.EvcilHayvanId,
                HayvanAdi = randevu.EvcilHayvan?.Ad ?? string.Empty,
                AsiAdi = asi.AsiAdi,
                YapildigiTarih = asi.YapildigiTarih,
                SonrakiDozTarihi = asi.SonrakiDozTarihi
            };
        }

        public async Task<(bool Basarili, string Mesaj)> HekimRandevudanAsiGuncelleAsync(
            AsiKaydiDuzenleViewModel asiModel, string appUserId)
        {
            // IDOR Koruması: Hekim yalnızca kendi randevusundaki hastanın resmi aşı kaydını düzenleyebilir
            var randevu = await _context.Randevular
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == asiModel.RandevuId && r.VeterinerHekim!.AppUserId == appUserId);

            if (randevu == null)
            {
                return (false, "Randevu bulunamadı veya bu hastanın aşı kaydını düzenleme yetkiniz yok.");
            }

            if (randevu.Durum == RandevuDurumu.Reddedildi || randevu.Durum == RandevuDurumu.IptalEdildi)
            {
                return (false, "İptal edilmiş veya reddedilmiş bir randevu üzerinden aşı kaydı düzenlenemez.");
            }

            // Formdan gelen EvcilHayvanId'ye güvenilmez; randevudaki hasta zorlanır
            asiModel.EvcilHayvanId = randevu.EvcilHayvanId;
            return await _hayvanService.VeterinerAsiKaydiGuncelleAsync(asiModel);
        }

        // ==================== KLİNİK SAHİBİ YETKİ KONTROLÜ ====================

        public async Task<(bool KlinikSahibiMi, VeterinerHekim? Hekim, Klinik? Klinik)> KlinikSahibiBilgisiGetirAsync(
            string appUserId)
        {
            var hekim = await _context.VeterinerHekimler
                .Include(v => v.Klinik)
                .FirstOrDefaultAsync(v => v.AppUserId == appUserId);

            if (hekim == null || hekim.Klinik == null)
            {
                return (false, null, null);
            }

            bool klinikSahibiMi = hekim.Klinik.SahipUserId == appUserId;
            return (klinikSahibiMi, hekim, hekim.Klinik);
        }
    }
}
