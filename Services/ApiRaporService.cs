using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Data;
using VeterinerKlinikSistemi.Models.DTOs;
using VeterinerKlinikSistemi.Models.Entities;

namespace VeterinerKlinikSistemi.Services
{
    // API ve MCP'nin okuma sorguları; sonuçlar DTO'ya çevrilir
    public class ApiRaporService : IApiRaporService
    {
        private readonly ApplicationDbContext _context;
        private static readonly TimeSpan TurkiyeUtcFarki = TimeSpan.FromHours(3);

        public ApiRaporService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<KlinikApiDto>> KlinikleriFiltreleAsync(string? arama, string? hizmetAdi)
        {
            // Filtreler IQueryable'a eklenir, sorgu ToListAsync'te çalışır
            var sorgu = _context.Klinikler
                .AsNoTracking()
                .Include(k => k.Hizmetler)
                .Include(k => k.VeterinerHekimler)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama))
            {
                var terim = arama.Trim().ToLower();
                sorgu = sorgu.Where(k =>
                    k.Ad.ToLower().Contains(terim) ||
                    k.Adres.ToLower().Contains(terim));
            }

            if (!string.IsNullOrWhiteSpace(hizmetAdi))
            {
                var hizmetTerim = hizmetAdi.Trim().ToLower();
                sorgu = sorgu.Where(k =>
                    k.Hizmetler.Any(h => h.Ad.ToLower().Contains(hizmetTerim)));
            }

            return await sorgu
                .OrderBy(k => k.Ad)
                // Select ile yalnızca gereken alanlar çekilir
                .Select(k => new KlinikApiDto
                {
                    Id = k.Id,
                    Ad = k.Ad,
                    Adres = k.Adres,
                    Telefon = k.Telefon,
                    AcilisSaati = k.AcilisSaati.ToString("HH:mm"),
                    KapanisSaati = k.KapanisSaati.ToString("HH:mm"),
                    HizmetSayisi = k.Hizmetler.Count,
                    HekimSayisi = k.VeterinerHekimler.Count,
                    Hizmetler = k.Hizmetler
                        .OrderBy(h => h.Ad)
                        .Select(h => new HizmetOzetDto
                        {
                            Id = h.Id,
                            Ad = h.Ad,
                            SureDakika = h.SureDakika,
                            Ucret = h.Ucret
                        }).ToList()
                })
                .ToListAsync();
        }

        public async Task<KlinikApiDto?> KlinikDetayDtoGetirAsync(int id)
        {
            return await _context.Klinikler
                .AsNoTracking()
                .Where(k => k.Id == id)
                .Select(k => new KlinikApiDto
                {
                    Id = k.Id,
                    Ad = k.Ad,
                    Adres = k.Adres,
                    Telefon = k.Telefon,
                    AcilisSaati = k.AcilisSaati.ToString("HH:mm"),
                    KapanisSaati = k.KapanisSaati.ToString("HH:mm"),
                    HizmetSayisi = k.Hizmetler.Count,
                    HekimSayisi = k.VeterinerHekimler.Count,
                    Hizmetler = k.Hizmetler
                        .OrderBy(h => h.Ad)
                        .Select(h => new HizmetOzetDto
                        {
                            Id = h.Id,
                            Ad = h.Ad,
                            SureDakika = h.SureDakika,
                            Ucret = h.Ucret
                        }).ToList()
                })
                .FirstOrDefaultAsync();
        }

        // Klinik, uzmanlık, hizmet ve güne göre hekim filtresi
        public async Task<List<VeterinerApiDto>> VeterinerleriFiltreleAsync(
            int? klinikId, string? uzmanlik, int? hizmetId, DayOfWeek? gun)
        {
            var sorgu = _context.VeterinerHekimler
                .AsNoTracking()
                .Include(v => v.Klinik)
                .Include(v => v.VerebildigiHizmetler)
                .Include(v => v.MusaitlikSaatleri)
                .AsQueryable();

            if (klinikId.HasValue)
            {
                sorgu = sorgu.Where(v => v.KlinikId == klinikId.Value);
            }

            if (!string.IsNullOrWhiteSpace(uzmanlik))
            {
                var terim = uzmanlik.Trim().ToLower();
                sorgu = sorgu.Where(v => v.UzmanlikAlani.ToLower().Contains(terim));
            }

            if (hizmetId.HasValue)
            {
                sorgu = sorgu.Where(v => v.VerebildigiHizmetler.Any(h => h.Id == hizmetId.Value));
            }

            if (gun.HasValue)
            {
                sorgu = sorgu.Where(v => v.MusaitlikSaatleri.Any(m => m.Gun == gun.Value));
            }

            var liste = await sorgu
                .OrderBy(v => v.Ad)
                .ThenBy(v => v.Soyad)
                .ToListAsync();

            return liste.Select(v => new VeterinerApiDto
            {
                Id = v.Id,
                AdSoyad = $"Vet. Hek. {v.Ad} {v.Soyad}",
                UzmanlikAlani = v.UzmanlikAlani,
                KlinikId = v.KlinikId,
                KlinikAdi = v.Klinik?.Ad ?? string.Empty,
                VerebildigiHizmetler = v.VerebildigiHizmetler.Select(h => h.Ad).OrderBy(x => x).ToList(),
                CalismaGunleri = v.MusaitlikSaatleri
                    .OrderBy(m => m.Gun)
                    .Select(m => $"{m.Gun}: {m.BaslangicSaati:HH\\:mm}-{m.BitisSaati:HH\\:mm}")
                    .ToList()
            }).ToList();
        }

        // Üyenin randevuları, isteğe bağlı durum filtresiyle
        public async Task<List<RandevuApiDto>> KullaniciRandevulariniDtoGetirAsync(string sahipId, string? durum)
        {
            var sorgu = _context.Randevular
                .AsNoTracking()
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Hizmet).ThenInclude(h => h!.Klinik)
                .Include(r => r.VeterinerHekim)
                .Where(r => r.EvcilHayvan!.SahipId == sahipId);

            if (!string.IsNullOrWhiteSpace(durum) &&
                Enum.TryParse<RandevuDurumu>(durum, ignoreCase: true, out var parsedDurum))
            {
                sorgu = sorgu.Where(r => r.Durum == parsedDurum);
            }

            var randevular = await sorgu
                .OrderByDescending(r => r.RandevuBaslangic)
                .ToListAsync();

            return randevular.Select(r => new RandevuApiDto
            {
                Id = r.Id,
                EvcilHayvanAdi = r.EvcilHayvan?.Ad ?? string.Empty,
                KlinikAdi = r.Hizmet?.Klinik?.Ad ?? string.Empty,
                HizmetAdi = r.Hizmet?.Ad ?? string.Empty,
                VeterinerHekim = r.VeterinerHekim != null
                    ? $"Vet. Hek. {r.VeterinerHekim.Ad} {r.VeterinerHekim.Soyad}"
                    : string.Empty,
                // UTC saatler Türkiye saatine çevrilir
                RandevuBaslangicYerel = r.RandevuBaslangic + TurkiyeUtcFarki,
                RandevuBitisYerel = r.RandevuBitis + TurkiyeUtcFarki,
                SureDakika = r.SureDakika,
                Ucret = r.Ucret,
                Durum = r.Durum.ToString(),
                MuayeneNotu = r.MuayeneNotu
            }).ToList();
        }

        // Klinik özeti: durum sayıları, gelir, en çok alınan hizmet
        public async Task<KlinikRaporApiDto?> KlinikRaporuGetirAsync(
            int klinikId, DateOnly? baslangic, DateOnly? bitis)
        {
            var klinik = await _context.Klinikler
                .AsNoTracking()
                .FirstOrDefaultAsync(k => k.Id == klinikId);

            if (klinik == null)
            {
                return null;
            }

            var sorgu = _context.Randevular
                .AsNoTracking()
                .Include(r => r.Hizmet)
                .Where(r => r.Hizmet!.KlinikId == klinikId);

            if (baslangic.HasValue)
            {
                var baslangicUtc = DateTime.SpecifyKind(
                    baslangic.Value.ToDateTime(TimeOnly.MinValue) - TurkiyeUtcFarki,
                    DateTimeKind.Utc);
                sorgu = sorgu.Where(r => r.RandevuBaslangic >= baslangicUtc);
            }

            if (bitis.HasValue)
            {
                var bitisUtc = DateTime.SpecifyKind(
                    bitis.Value.AddDays(1).ToDateTime(TimeOnly.MinValue) - TurkiyeUtcFarki,
                    DateTimeKind.Utc);
                sorgu = sorgu.Where(r => r.RandevuBaslangic < bitisUtc);
            }

            var kayitlar = await sorgu.ToListAsync();

            var enPopulerHizmet = kayitlar
                .GroupBy(r => r.Hizmet?.Ad ?? "Bilinmiyor")
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefault();

            return new KlinikRaporApiDto
            {
                KlinikId = klinik.Id,
                KlinikAdi = klinik.Ad,
                ToplamRandevuSayisi = kayitlar.Count,
                BekleyenSayisi = kayitlar.Count(r => r.Durum == RandevuDurumu.Bekliyor),
                OnaylananSayisi = kayitlar.Count(r => r.Durum == RandevuDurumu.Onaylandi),
                TamamlananSayisi = kayitlar.Count(r => r.Durum == RandevuDurumu.Tamamlandi),
                IptalVeyaRedSayisi = kayitlar.Count(r =>
                    r.Durum == RandevuDurumu.IptalEdildi || r.Durum == RandevuDurumu.Reddedildi),
                // Gelire yalnızca tamamlanan randevular girer
                TamamlananToplamGelir = kayitlar
                    .Where(r => r.Durum == RandevuDurumu.Tamamlandi)
                    .Sum(r => r.Ucret),
                EnPopulerHizmet = enPopulerHizmet
            };
        }
    }
}