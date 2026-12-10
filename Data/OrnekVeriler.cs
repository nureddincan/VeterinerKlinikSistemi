using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Models.Entities;

namespace VeterinerKlinikSistemi.Data
{
    // Denemek için örnek veriler
    public static class OrnekVeriler
    {
        private const string Parola = "sau";
        private const string IlkUyeEposta = "ayse.demir@example.com";

        public static async Task EkleAsync(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            // İlk örnek üye varsa veriler daha önce eklenmiştir
            if (await userManager.FindByEmailAsync(IlkUyeEposta) != null)
            {
                return;
            }

            // Hata olursa yarım veri kalmasın diye hepsi tek transaction içinde
            await using var islem = await context.Database.BeginTransactionAsync();

            await KlinikleriEkleAsync(context, userManager);
            await UyeleriEkleAsync(context, userManager);

            await context.SaveChangesAsync();
            await islem.CommitAsync();
        }

        private static async Task KlinikleriEkleAsync(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            DayOfWeek[] haftaIci = { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday };

            var pati = await context.Klinikler
                .Include(k => k.Hizmetler)
                .FirstOrDefaultAsync(k => k.Ad == "Sakarya Pati Veteriner Kliniği");

            // İlk klinik duruyorsa ona ikinci bir hekim eklenir
            if (pati != null)
            {
                await HekimEkleAsync(context, userManager, pati, "Zeynep", "Kaya", "zeynep.kaya@example.com",
                    "Dermatoloji ve Koruyucu Hekimlik", pati.Hizmetler, new(10, 0), new(18, 0),
                    DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday);
            }

            var muayene1 = YeniHizmet("Genel Muayene", "Fiziksel muayene ve genel sağlık kontrolü", 30, 550);
            var kuduz = YeniHizmet("Kuduz Aşısı", "Yıllık kuduz aşısı uygulaması ve kayıt", 15, 600);
            var kisirlastirma = YeniHizmet("Kısırlaştırma", "Anestezi ve operasyon sonrası kontrol dahil", 90, 3500);
            var bakim = YeniHizmet("Tıraş ve Bakım", "Tüy tıraşı, tırnak kesimi ve kulak temizliği", 60, 800);

            var dostlar = new Klinik
            {
                Ad = "Adapazarı Dostlar Veteriner Kliniği",
                Adres = "Semerciler Mah., Adapazarı / Sakarya",
                Telefon = "0264 555 12 34",
                AcilisSaati = new(8, 30),
                KapanisSaati = new(19, 0),
                Hizmetler = { muayene1, kuduz, kisirlastirma, bakim }
            };
            context.Klinikler.Add(dostlar);

            await HekimEkleAsync(context, userManager, dostlar, "Mehmet", "Aydın", "mehmet.aydin@example.com",
                "Cerrahi", new[] { muayene1, kuduz, kisirlastirma }, new(8, 30), new(16, 0), haftaIci);

            await HekimEkleAsync(context, userManager, dostlar, "Selin", "Arslan", "selin.arslan@example.com",
                "Küçük Hayvan Hekimliği", new[] { muayene1, kuduz, bakim }, new(11, 0), new(19, 0),
                DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday);

            var muayene2 = YeniHizmet("Genel Muayene", "Fiziksel muayene ve genel sağlık kontrolü", 30, 500);
            var dermatoloji = YeniHizmet("Dermatoloji Muayenesi", "Deri, tüy ve alerji değerlendirmesi", 40, 900);
            var egzotik = YeniHizmet("Egzotik Hayvan Muayenesi", "Kuş, tavşan ve kemirgen muayenesi", 45, 850);
            var dis = YeniHizmet("Diş Taşı Temizliği", "Ultrasonik cihaz ile ağız ve diş bakımı", 45, 1600);

            var yasam = new Klinik
            {
                Ad = "Erenler Yaşam Veteriner Kliniği",
                Adres = "Yeni Mah., Erenler / Sakarya",
                Telefon = "0264 555 56 78",
                AcilisSaati = new(9, 0),
                KapanisSaati = new(18, 0),
                Hizmetler = { muayene2, dermatoloji, egzotik, dis }
            };
            context.Klinikler.Add(yasam);

            await HekimEkleAsync(context, userManager, yasam, "Burak", "Şahin", "burak.sahin@example.com",
                "Egzotik Hayvan Hekimliği", new[] { muayene2, egzotik }, new(9, 0), new(17, 0), haftaIci);

            await HekimEkleAsync(context, userManager, yasam, "Elif", "Çelik", "elif.celik@example.com",
                "Dermatoloji", new[] { muayene2, dermatoloji, dis }, new(10, 0), new(18, 0),
                DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday, DayOfWeek.Saturday);
        }

        private static async Task UyeleriEkleAsync(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            // Aşı tarihleri bugüne göre verilir, "yaklaşan aşı" örnekleri güncel kalır
            var bugun = DateOnly.FromDateTime(DateTime.Today);

            var ayse = await KullaniciEkleAsync(userManager, "Ayşe", "Demir", IlkUyeEposta, "0555 000 00 01", "Uye");
            var can = await KullaniciEkleAsync(userManager, "Can", "Öztürk", "can.ozturk@example.com", "0555 000 00 02", "Uye");
            var merve = await KullaniciEkleAsync(userManager, "Merve", "Koç", "merve.koc@example.com", "0555 000 00 03", "Uye");
            var emre = await KullaniciEkleAsync(userManager, "Emre", "Yıldız", "emre.yildiz@example.com", "0555 000 00 04", "Uye");

            context.EvcilHayvanlar.AddRange(
                new EvcilHayvan
                {
                    Ad = "Pamuk",
                    Tur = "Kedi",
                    Irk = "Van Kedisi",
                    DogumTarihi = new(2023, 4, 12),
                    Kilo = 4.2m,
                    SahipId = ayse.Id,
                    AsiKayitlari =
                    {
                        YeniAsi("Karma Aşı", bugun.AddMonths(-11), bugun.AddMonths(1), true),
                        YeniAsi("Kuduz Aşısı", bugun.AddMonths(-8), bugun.AddMonths(4), true)
                    }
                },
                new EvcilHayvan
                {
                    Ad = "Karabaş",
                    Tur = "Köpek",
                    Irk = "Kangal",
                    DogumTarihi = new(2022, 6, 1),
                    Kilo = 48m,
                    SahipId = ayse.Id,
                    AsiKayitlari = { YeniAsi("Kuduz Aşısı", bugun.AddMonths(-10), bugun.AddMonths(2), true) }
                },
                new EvcilHayvan
                {
                    Ad = "Zeytin",
                    Tur = "Kedi",
                    Irk = "British Shorthair",
                    DogumTarihi = new(2024, 2, 10),
                    Kilo = 3.8m,
                    SahipId = can.Id,
                    AsiKayitlari = { YeniAsi("Karma Aşı", bugun.AddMonths(-13), bugun.AddMonths(-1), false) }
                },
                new EvcilHayvan
                {
                    Ad = "Limon",
                    Tur = "Kuş",
                    Irk = "Muhabbet Kuşu",
                    DogumTarihi = new(2025, 3, 5),
                    Kilo = 0.05m,
                    SahipId = merve.Id
                },
                new EvcilHayvan
                {
                    Ad = "Fındık",
                    Tur = "Tavşan",
                    Irk = "Hollanda Lop",
                    DogumTarihi = new(2024, 8, 20),
                    Kilo = 1.9m,
                    SahipId = merve.Id,
                    AsiKayitlari = { YeniAsi("Miksomatozis Aşısı", bugun.AddMonths(-5), bugun.AddMonths(1), true) }
                },
                new EvcilHayvan
                {
                    Ad = "Max",
                    Tur = "Köpek",
                    Irk = "Golden Retriever",
                    DogumTarihi = new(2021, 11, 15),
                    Kilo = 31.5m,
                    SahipId = emre.Id,
                    AsiKayitlari =
                    {
                        YeniAsi("Karma Aşı", bugun.AddMonths(-6), bugun.AddMonths(6), true),
                        YeniAsi("İç ve Dış Parazit Uygulaması", bugun.AddMonths(-2), bugun.AddMonths(1), false)
                    }
                });
        }

        private static Hizmet YeniHizmet(string ad, string aciklama, int sureDakika, decimal ucret) =>
            new() { Ad = ad, Aciklama = aciklama, SureDakika = sureDakika, Ucret = ucret };

        private static AsiKaydi YeniAsi(string ad, DateOnly yapildigi, DateOnly sonrakiDoz, bool onayli) =>
            new() { AsiAdi = ad, YapildigiTarih = yapildigi, SonrakiDozTarihi = sonrakiDoz, VeterinerOnayliMi = onayli };

        // Kullanıcıyı oluşturup rolünü atar
        private static async Task<AppUser> KullaniciEkleAsync(
            UserManager<AppUser> userManager, string ad, string soyad, string eposta, string? telefon, string rol)
        {
            var kullanici = new AppUser
            {
                UserName = eposta,
                Email = eposta,
                Ad = ad,
                Soyad = soyad,
                PhoneNumber = telefon,
                EmailConfirmed = true
            };

            var sonuc = await userManager.CreateAsync(kullanici, Parola);
            if (!sonuc.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Örnek kullanıcı oluşturulamadı ({eposta}): {string.Join(", ", sonuc.Errors.Select(e => e.Description))}");
            }

            await userManager.AddToRoleAsync(kullanici, rol);
            return kullanici;
        }

        // Hekim hesabı, hekim profili ve çalışma günleri birlikte eklenir
        private static async Task HekimEkleAsync(
            ApplicationDbContext context, UserManager<AppUser> userManager, Klinik klinik,
            string ad, string soyad, string eposta, string uzmanlik, IEnumerable<Hizmet> hizmetler,
            TimeOnly baslangic, TimeOnly bitis, params DayOfWeek[] gunler)
        {
            var kullanici = await KullaniciEkleAsync(userManager, ad, soyad, eposta, null, "Veteriner");

            var hekim = new VeterinerHekim
            {
                Ad = ad,
                Soyad = soyad,
                UzmanlikAlani = uzmanlik,
                AppUserId = kullanici.Id,
                Klinik = klinik,
                VerebildigiHizmetler = hizmetler.ToList()
            };

            foreach (var gun in gunler)
            {
                hekim.MusaitlikSaatleri.Add(new HekimMusaitlik { Gun = gun, BaslangicSaati = baslangic, BitisSaati = bitis });
            }

            context.VeterinerHekimler.Add(hekim);
            // Sahibi olmayan klinikte ilk eklenen hekim sahip olur
            klinik.SahipUserId ??= kullanici.Id;
        }
    }
}
