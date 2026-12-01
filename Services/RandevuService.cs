using Microsoft.EntityFrameworkCore;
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

        public async Task<(bool Basarili, string Mesaj, List<UygunSaatSlotDto> Saatler)> UygunSaatleriHesaplaAsync(
            int veterinerHekimId, int hizmetId, DateOnly tarih)
        {
            var hizmet = await _context.Hizmetler.FindAsync(hizmetId);
            if (hizmet == null)
            {
                return (false, "Seçilen hizmet bulunamadı.", new());
            }

            var hekim = await _context.VeterinerHekimler
                .Include(v => v.MusaitlikSaatleri)
                .FirstOrDefaultAsync(v => v.Id == veterinerHekimId && v.KlinikId == hizmet.KlinikId);

            if (hekim == null)
            {
                return (false, "Seçilen veteriner hekim bulunamadı.", new());
            }

            // İlgili gün için hekimin çalışma saatini bul
            var gunlukMesai = hekim.MusaitlikSaatleri.FirstOrDefault(m => m.Gun == tarih.DayOfWeek);
            if (gunlukMesai == null)
            {
                return (false, "Veteriner hekim seçilen günde çalışmamaktadır.", new());
            }

            // O güne ait aktif (Bekliyor veya Onaylandi) randevuları tek sorguda çek
            var gunBaslangicUtc = YerelZamaniUtcYap(tarih, TimeOnly.MinValue);
            var gunBitisUtc = YerelZamaniUtcYap(tarih.AddDays(1), TimeOnly.MinValue);

            var aktifRandevular = await _context.Randevular
                .Where(r => r.VeterinerHekimId == veterinerHekimId
                            && (r.Durum == RandevuDurumu.Bekliyor || r.Durum == RandevuDurumu.Onaylandi)
                            && r.RandevuBaslangic < gunBitisUtc
                            && r.RandevuBitis > gunBaslangicUtc)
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
                return (false, "Seçilen tarihte bu işlem süresi için uygun boş saat kalmamıştır.", slotListesi);
            }

            return (true, "Uygun saatler listelendi.", slotListesi);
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

        public async Task<(bool Basarili, string Mesaj)> RandevuOlusturAsync(RandevuOlusturViewModel model, string sahipId)
        {
            // 1. IDOR Koruması: Evcil hayvan üyeye mi ait?
            var hayvanSahibiMi = await _context.EvcilHayvanlar
                .AnyAsync(h => h.Id == model.EvcilHayvanId && h.SahipId == sahipId);

            if (!hayvanSahibiMi)
            {
                return (false, "Seçilen evcil hayvan size ait değil veya bulunamadı.");
            }

            // 2. Hizmet ve Hekim uzmanlık eşleşmesi kontrolü
            var hizmet = await _context.Hizmetler
                .FirstOrDefaultAsync(h => h.Id == model.HizmetId && h.KlinikId == model.KlinikId);

            if (hizmet == null)
            {
                return (false, "Seçilen hizmet bu klinikte bulunmuyor.");
            }

            var hekim = await _context.VeterinerHekimler
                .Include(v => v.VerebildigiHizmetler)
                .Include(v => v.MusaitlikSaatleri)
                .FirstOrDefaultAsync(v => v.Id == model.VeterinerHekimId && v.KlinikId == model.KlinikId);

            if (hekim == null || !hekim.VerebildigiHizmetler.Any(h => h.Id == model.HizmetId))
            {
                return (false, "Seçilen veteriner hekim bu hizmeti vermemektedir.");
            }

            // 3. Süre bazlı bitiş hesabı ve geçmiş zaman kontrolü
            var baslangicYerel = model.Tarih.ToDateTime(model.BaslangicSaati);
            if (baslangicYerel <= SuAnTurkiyeYerel())
            {
                return (false, "Geçmiş bir tarih veya saate randevu oluşturulamaz.");
            }

            var bitisSpan = model.BaslangicSaati.ToTimeSpan() + TimeSpan.FromMinutes(hizmet.SureDakika);
            if (bitisSpan >= TimeSpan.FromDays(1))
            {
                return (false, "Randevu bitiş saati gün sonunu aşamaz.");
            }
            var bitisSaati = TimeOnly.FromTimeSpan(bitisSpan);

            // 4. Hekim haftalık müsaitlik ve mesai taşma kontrolü
            var gunlukMesai = hekim.MusaitlikSaatleri.FirstOrDefault(m => m.Gun == model.Tarih.DayOfWeek);
            if (gunlukMesai == null)
            {
                return (false, "Veteriner hekim seçilen günde hizmet vermemektedir.");
            }

            if (model.BaslangicSaati < gunlukMesai.BaslangicSaati || bitisSaati > gunlukMesai.BitisSaati)
            {
                return (false,
                    $"Seçilen işlem ({hizmet.SureDakika} dk) hekimin mesai saatleri ({gunlukMesai.BaslangicSaati:HH\\:mm} - {gunlukMesai.BitisSaati:HH\\:mm}) dışına taşmaktadır.");
            }

            // 5. Çakışma (Overlap) Kontrolü
            var baslangicUtc = YerelZamaniUtcYap(model.Tarih, model.BaslangicSaati);
            var bitisUtc = YerelZamaniUtcYap(model.Tarih, bitisSaati);

            bool cakismaVar = await _context.Randevular.AnyAsync(r =>
                r.VeterinerHekimId == model.VeterinerHekimId &&
                (r.Durum == RandevuDurumu.Bekliyor || r.Durum == RandevuDurumu.Onaylandi) &&
                baslangicUtc < r.RandevuBitis &&
                bitisUtc > r.RandevuBaslangic);

            if (cakismaVar)
            {
                return (false, "Seçilen saat aralığında veteriner hekimin başka bir randevusu bulunmaktadır.");
            }

            // 6. Snapshot (Fiyat & Süre Sabitleme) ile Randevuyu Kaydet
            var yeniRandevu = new Randevu
            {
                EvcilHayvanId = model.EvcilHayvanId,
                HizmetId = model.HizmetId,
                VeterinerHekimId = model.VeterinerHekimId,
                RandevuBaslangic = baslangicUtc,
                RandevuBitis = bitisUtc,
                Durum = RandevuDurumu.Bekliyor,
                Ucret = hizmet.Ucret,
                SureDakika = hizmet.SureDakika
            };

            _context.Randevular.Add(yeniRandevu);
            await _context.SaveChangesAsync();

            return (true, "Randevu talebiniz oluşturuldu. Veteriner hekim onayı bekleniyor.");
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
            await _context.SaveChangesAsync();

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