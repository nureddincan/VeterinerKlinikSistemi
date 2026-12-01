using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Data;
using VeterinerKlinikSistemi.Models.DTOs;
using VeterinerKlinikSistemi.Models.Entities;

namespace VeterinerKlinikSistemi.Services
{
    public class ApiRaporService : IApiRaporService
    {
        private readonly ApplicationDbContext _context; // Veritabanı bağlamını temsil eden alan. Bu, veritabanı işlemlerini gerçekleştirmek için kullanılır.
        private static readonly TimeSpan TurkiyeUtcFarki = TimeSpan.FromHours(3); // Türkiye'nin UTC ile olan saat farkını temsil eden sabit. Türkiye, UTC+3 saat diliminde yer alır ve bu fark, tarih ve saat hesaplamalarında kullanılır.     

        public ApiRaporService(ApplicationDbContext context) // ApiRaporService sınıfının yapıcı metodu. Bu metod, ApplicationDbContext türünde bir parametre alır ve sınıfın _context alanını başlatır. Bu sayede, veritabanı işlemleri için gerekli olan bağlam sağlanmış olur.
        {
            _context = context;
        }

        public async Task<List<KlinikApiDto>> KlinikleriFiltreleAsync(string? arama, string? hizmetAdi)
        { // Klinikleri filtreleyerek KlinikApiDto türünde bir liste döndüren asenkron metod. Bu metod, isteğe bağlı olarak arama terimi ve hizmet adı parametrelerini alır ve bu kriterlere göre klinikleri filtreler.
            var sorgu = _context.Klinikler
                .AsNoTracking() // Veritabanı sorgusunun izlenmemesini sağlar. Bu, performansı artırır çünkü Entity Framework, sorgu sonucunu izlemeye gerek duymadan doğrudan veritabanından veri alır.
                .Include(k => k.Hizmetler) // Kliniklerin ilişkili hizmetlerini de sorguya dahil eder. Bu, her klinik ile ilişkili hizmetlerin de yüklenmesini sağlar.
                .Include(k => k.VeterinerHekimler) // Kliniklerin ilişkili veteriner hekimlerini de sorguya dahil eder. Bu, her klinik ile ilişkili veteriner hekimlerin de yüklenmesini sağlar.
                .AsQueryable(); // Sorguyu IQueryable türüne dönüştürür. Bu, sorgunun daha sonra filtreleme ve sıralama gibi işlemlerle dinamik olarak oluşturulmasına olanak tanır.

            if (!string.IsNullOrWhiteSpace(arama)) // Arama terimi boş veya yalnızca boşluk karakterlerinden oluşmuyorsa, filtreleme işlemi yapılır.
            {
                var terim = arama.Trim().ToLower(); // Arama terimini temizler ve küçük harfe çevirir. Bu, arama işleminin büyük/küçük harf duyarlılığını ortadan kaldırır ve daha esnek bir arama sağlar.
                sorgu = sorgu.Where(k =>
                    k.Ad.ToLower().Contains(terim) ||
                    k.Adres.ToLower().Contains(terim)); // Klinik adında veya adresinde arama terimini içeren klinikleri filtreler. Bu, kullanıcının girdiği arama terimine göre kliniklerin listelenmesini sağlar.
            }

            if (!string.IsNullOrWhiteSpace(hizmetAdi)) // Hizmet adı boş veya yalnızca boşluk karakterlerinden oluşmuyorsa, filtreleme işlemi yapılır.
            {
                var hizmetTerim = hizmetAdi.Trim().ToLower(); // Hizmet adını temizler ve küçük harfe çevirir. Bu, hizmet adı aramasının büyük/küçük harf duyarlılığını ortadan kaldırır ve daha esnek bir arama sağlar.
                sorgu = sorgu.Where(k =>
                    k.Hizmetler.Any(h => h.Ad.ToLower().Contains(hizmetTerim))); // Kliniklerin ilişkili hizmetlerinden herhangi birinin adında arama terimini içeren klinikleri filtreler. Bu, kullanıcının girdiği hizmet adına göre kliniklerin listelenmesini sağlar.
            }

            return await sorgu
                .OrderBy(k => k.Ad) // Klinikleri ada göre sıralar. Bu, kullanıcıya kliniklerin alfabetik sırayla listelenmesini sağlar.
                .Select(k => new KlinikApiDto // KlinikApiDto türünde yeni bir nesne oluşturur ve klinik bilgilerini bu nesneye aktarır. Bu, veritabanından alınan klinik verilerini API yanıtı olarak döndürmek için kullanılır.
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
                        { // HizmetOzetDto türünde yeni bir nesne oluşturur ve hizmet bilgilerini bu nesneye aktarır. Bu, her klinik için ilişkili hizmetlerin özet bilgilerini API yanıtı olarak döndürmek için kullanılır.
                            Id = h.Id,
                            Ad = h.Ad,
                            SureDakika = h.SureDakika,
                            Ucret = h.Ucret
                        }).ToList() // Hizmet özetlerini listeye dönüştürür. Bu, her klinik için ilişkili hizmetlerin özet bilgilerinin bir listesini API yanıtı olarak döndürmek için kullanılır.
                })
                .ToListAsync(); // Sorguyu asenkron olarak çalıştırır ve KlinikApiDto türünde bir liste döndürür. Bu, veritabanı işlemlerinin engellenmeden gerçekleştirilmesini sağlar ve API yanıtının oluşturulmasını tamamlar.
        }

        public async Task<KlinikApiDto?> KlinikDetayDtoGetirAsync(int id)
        { // Belirli bir klinik için detaylı KlinikApiDto döndüren asenkron metod. Bu metod, klinik kimliğini parametre olarak alır ve bu kimliğe sahip klinik bilgilerini veritabanından getirir.
            return await _context.Klinikler
                .AsNoTracking() // Veritabanı sorgusunun izlenmemesini sağlar. Bu, performansı artırır çünkü Entity Framework, sorgu sonucunu izlemeye gerek duymadan doğrudan veritabanından veri alır.
                .Where(k => k.Id == id) // Klinik kimliği verilen id ile eşleşen klinikleri filtreler. Bu, belirli bir klinik için detaylı bilgilerin alınmasını sağlar.
                .Select(k => new KlinikApiDto // KlinikApiDto türünde yeni bir nesne oluşturur ve klinik bilgilerini bu nesneye aktarır. Bu, veritabanından alınan klinik verilerini API yanıtı olarak döndürmek için kullanılır.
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
                        .Select(h => new HizmetOzetDto // HizmetOzetDto türünde yeni bir nesne oluşturur ve hizmet bilgilerini bu nesneye aktarır. Bu, her klinik için ilişkili hizmetlerin özet bilgilerini API yanıtı olarak döndürmek için kullanılır.
                        {
                            Id = h.Id,
                            Ad = h.Ad,
                            SureDakika = h.SureDakika,
                            Ucret = h.Ucret
                        }).ToList() // Hizmet özetlerini listeye dönüştürür. Bu, her klinik için ilişkili hizmetlerin özet bilgilerinin bir listesini API yanıtı olarak döndürmek için kullanılır.
                })
                .FirstOrDefaultAsync(); // Sorguyu asenkron olarak çalıştırır ve KlinikApiDto türünde bir nesne döndürür. Eğer klinik bulunamazsa null döner. Bu, veritabanı işlemlerinin engellenmeden gerçekleştirilmesini sağlar ve API yanıtının oluşturulmasını tamamlar.
        }

        public async Task<List<VeterinerApiDto>> VeterinerleriFiltreleAsync(
            int? klinikId, string? uzmanlik, int? hizmetId, DayOfWeek? gun) // Veteriner hekimleri filtreleyerek VeterinerApiDto türünde bir liste döndüren asenkron metod. Bu metod, isteğe bağlı olarak klinik kimliği, uzmanlık alanı, hizmet kimliği ve çalışma günü parametrelerini alır ve bu kriterlere göre veteriner hekimleri filtreler.
        {
            var sorgu = _context.VeterinerHekimler // Veteriner hekimler tablosunu temsil eden sorgu. Bu sorgu, veteriner hekimleri veritabanından almak için kullanılır.
                .AsNoTracking() // Veritabanı sorgusunun izlenmemesini sağlar. Bu, performansı artırır çünkü Entity Framework, sorgu sonucunu izlemeye gerek duymadan doğrudan veritabanından veri alır.
                .Include(v => v.Klinik) // Veteriner hekimlerin ilişkili kliniklerini de sorguya dahil eder. Bu, her veteriner hekim ile ilişkili klinik bilgilerini de yükler.
                .Include(v => v.VerebildigiHizmetler) // Veteriner hekimlerin ilişkili verebildiği hizmetlerini de sorguya dahil eder. Bu, her veteriner hekim ile ilişkili hizmet bilgilerini de yükler.
                .Include(v => v.MusaitlikSaatleri) // Veteriner hekimlerin ilişkili müsaitlik saatlerini de sorguya dahil eder. Bu, her veteriner hekim ile ilişkili çalışma günleri ve saatlerini de yükler.
                .AsQueryable(); // Sorguyu IQueryable türüne dönüştürür. Bu, sorgunun daha sonra filtreleme ve sıralama gibi işlemlerle dinamik olarak oluşturulmasına olanak tanır.

            if (klinikId.HasValue) // Klinik kimliği verilmişse, sorguyu bu klinik kimliği ile filtreler. Bu, belirli bir klinikte çalışan veteriner hekimleri listelemek için kullanılır.
            {
                sorgu = sorgu.Where(v => v.KlinikId == klinikId.Value);
            }

            if (!string.IsNullOrWhiteSpace(uzmanlik)) // Uzmanlık alanı boş veya yalnızca boşluk karakterlerinden oluşmuyorsa, filtreleme işlemi yapılır.
            {
                var terim = uzmanlik.Trim().ToLower();
                sorgu = sorgu.Where(v => v.UzmanlikAlani.ToLower().Contains(terim));
            }

            if (hizmetId.HasValue) // Hizmet kimliği verilmişse, sorguyu bu hizmet kimliği ile filtreler. Bu, belirli bir hizmeti verebilen veteriner hekimleri listelemek için kullanılır.
            {
                sorgu = sorgu.Where(v => v.VerebildigiHizmetler.Any(h => h.Id == hizmetId.Value));
            }

            if (gun.HasValue) // Çalışma günü verilmişse, sorguyu bu gün ile filtreler. Bu, belirli bir günde çalışabilen veteriner hekimleri listelemek için kullanılır.
            {
                sorgu = sorgu.Where(v => v.MusaitlikSaatleri.Any(m => m.Gun == gun.Value));
            }

            var liste = await sorgu
                .OrderBy(v => v.Ad)
                .ThenBy(v => v.Soyad)
                .ToListAsync();

            return liste.Select(v => new VeterinerApiDto
            { // VeterinerApiDto türünde yeni bir nesne oluşturur ve veteriner hekim bilgilerini bu nesneye aktarır. Bu, veritabanından alınan veteriner hekim verilerini API yanıtı olarak döndürmek için kullanılır.
                Id = v.Id,
                AdSoyad = $"Vet. Hek. {v.Ad} {v.Soyad}",
                UzmanlikAlani = v.UzmanlikAlani,
                KlinikId = v.KlinikId,
                KlinikAdi = v.Klinik?.Ad ?? string.Empty,
                VerebildigiHizmetler = v.VerebildigiHizmetler.Select(h => h.Ad).OrderBy(x => x).ToList(), // Veteriner hekimlerin verebildiği hizmetlerin adlarını alır, alfabetik olarak sıralar ve listeye dönüştürür. Bu, her veteriner hekim için ilişkili hizmetlerin adlarının bir listesini API yanıtı olarak döndürmek için kullanılır.
                CalismaGunleri = v.MusaitlikSaatleri
                    .OrderBy(m => m.Gun)
                    .Select(m => $"{m.Gun}: {m.BaslangicSaati:HH\\:mm}-{m.BitisSaati:HH\\:mm}")
                    .ToList()
            }).ToList();
        }

        public async Task<List<RandevuApiDto>> KullaniciRandevulariniDtoGetirAsync(string sahipId, string? durum) // Kullanıcının randevularını filtreleyerek RandevuApiDto türünde bir liste döndüren asenkron metod. Bu metod, kullanıcı kimliğini ve isteğe bağlı olarak durum parametresini alır ve bu kriterlere göre kullanıcının randevularını filtreler.
        {
            var sorgu = _context.Randevular
                .AsNoTracking() // Veritabanı sorgusunun izlenmemesini sağlar. Bu, performansı artırır çünkü Entity Framework, sorgu sonucunu izlemeye gerek duymadan doğrudan veritabanından veri alır.
                .Include(r => r.EvcilHayvan) // Randevuların ilişkili evcil hayvanlarını da sorguya dahil eder. Bu, her randevu ile ilişkili evcil hayvan bilgilerini de yükler.
                .Include(r => r.Hizmet).ThenInclude(h => h!.Klinik) // Randevuların ilişkili hizmetlerini ve bu hizmetlerin ilişkili kliniklerini de sorguya dahil eder. Bu, her randevu ile ilişkili hizmet ve klinik bilgilerini de yükler.
                .Include(r => r.VeterinerHekim) // Randevuların ilişkili veteriner hekimlerini de sorguya dahil eder. Bu, her randevu ile ilişkili veteriner hekim bilgilerini de yükler.
                .Where(r => r.EvcilHayvan!.SahipId == sahipId); // Randevuları, evcil hayvanın sahip kimliği verilen sahipId ile eşleşen randevularla filtreler. Bu, kullanıcının kendi evcil hayvanlarına ait randevuları listelemek için kullanılır.

            if (!string.IsNullOrWhiteSpace(durum) &&
                Enum.TryParse<RandevuDurumu>(durum, ignoreCase: true, out var parsedDurum)) // Durum parametresi boş veya yalnızca boşluk karakterlerinden oluşmuyorsa ve geçerli bir RandevuDurumu enum değerine dönüştürülebiliyorsa, filtreleme işlemi yapılır.
            {
                sorgu = sorgu.Where(r => r.Durum == parsedDurum); // Randevuları, durum parametresi ile eşleşen randevularla filtreler. Bu, kullanıcının kendi randevularını belirli bir durum (örneğin, Onaylandi, Bekliyor) ile filtreleyerek listelemek için kullanılır. 
            }

            var randevular = await sorgu
                .OrderByDescending(r => r.RandevuBaslangic) // Randevuları, randevu başlangıç tarihine göre azalan sırada sıralar. Bu, kullanıcının en son randevularını önce görmesini sağlar.
                .ToListAsync();

            return randevular.Select(r => new RandevuApiDto
            { // RandevuApiDto türünde yeni bir nesne oluşturur ve randevu bilgilerini bu nesneye aktarır. Bu, veritabanından alınan randevu verilerini API yanıtı olarak döndürmek için kullanılır.
                Id = r.Id,
                EvcilHayvanAdi = r.EvcilHayvan?.Ad ?? string.Empty,
                KlinikAdi = r.Hizmet?.Klinik?.Ad ?? string.Empty,
                HizmetAdi = r.Hizmet?.Ad ?? string.Empty,
                VeterinerHekim = r.VeterinerHekim != null
                    ? $"Vet. Hek. {r.VeterinerHekim.Ad} {r.VeterinerHekim.Soyad}"
                    : string.Empty,
                RandevuBaslangicYerel = r.RandevuBaslangic + TurkiyeUtcFarki,
                RandevuBitisYerel = r.RandevuBitis + TurkiyeUtcFarki,
                SureDakika = r.SureDakika,
                Ucret = r.Ucret,
                Durum = r.Durum.ToString(),
                MuayeneNotu = r.MuayeneNotu
            }).ToList();
        }

        public async Task<KlinikRaporApiDto?> KlinikRaporuGetirAsync(
            int klinikId, DateOnly? baslangic, DateOnly? bitis) // Klinik raporunu döndüren asenkron metod. Bu metod, klinik kimliğini ve isteğe bağlı olarak başlangıç ve bitiş tarihlerini alır ve bu kriterlere göre klinik raporunu oluşturur.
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
                TamamlananToplamGelir = kayitlar
                    .Where(r => r.Durum == RandevuDurumu.Tamamlandi)
                    .Sum(r => r.Ucret),
                EnPopulerHizmet = enPopulerHizmet
            };
        }
    }
}