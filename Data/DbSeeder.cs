using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Models.Entities;

namespace VeterinerKlinikSistemi.Data
{
    // Her açılışta çalışır, var olan veriyi tekrar eklemez
    public static class DbSeeder
    {
        public static async Task TohumlaAsync(IServiceProvider hizmetSaglayici)
        {
            // DbContext Scoped olduğu için açılışta elle scope açılır
            using var kapsam = hizmetSaglayici.CreateScope();
            var context = kapsam.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = kapsam.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var roleManager = kapsam.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Bekleyen migration'ları uygular
            await context.Database.MigrateAsync();

            // Sistemdeki üç rol
            string[] roller = { "Admin", "Veteriner", "Uye" };
            foreach (var rolAdi in roller)
            {
                if (!await roleManager.RoleExistsAsync(rolAdi))
                {
                    await roleManager.CreateAsync(new IdentityRole(rolAdi));
                }
            }

            // Admin hesabı (öğrenci numarası / sau)
            string adminEmail = "b231210041@sakarya.edu.tr";
            var adminKullanici = await userManager.FindByEmailAsync(adminEmail);

            if (adminKullanici == null)
            {
                adminKullanici = new AppUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    Ad = "Sistem",
                    Soyad = "Yöneticisi",
                    EmailConfirmed = true
                };

                // Parola veritabanına hash'lenerek yazılır
                var sonuc = await userManager.CreateAsync(adminKullanici, "sau");
                if (sonuc.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminKullanici, "Admin");
                }
            }

            // Hiç klinik yoksa ilk klinik, hizmetleri ve hekimi eklenir
            if (!await context.Klinikler.AnyAsync())
            {
                var klinik = new Klinik
                {
                    Ad = "Sakarya Pati Veteriner Kliniği",
                    Adres = "Serdivan, Sakarya",
                    Telefon = "0264 555 00 00",
                    AcilisSaati = new TimeOnly(9, 0),
                    KapanisSaati = new TimeOnly(18, 0)
                };

                context.Klinikler.Add(klinik);
                // Hizmetlere klinik.Id gerektiği için önce klinik kaydedilir
                await context.SaveChangesAsync();

                var muayene = new Hizmet
                {
                    Ad = "Genel Muayene",
                    Aciklama = "Kapsamlı fiziksel muayene ve sağlık kontrolü",
                    SureDakika = 30,
                    Ucret = 500m,
                    KlinikId = klinik.Id
                };

                var asi = new Hizmet
                {
                    Ad = "Karma Aşı Uygulaması",
                    Aciklama = "Yıllık koruyucu karma aşı ve takvim kaydı",
                    SureDakika = 20,
                    Ucret = 750m,
                    KlinikId = klinik.Id
                };

                var disTemizligi = new Hizmet
                {
                    Ad = "Diş Taşı Temizliği",
                    Aciklama = "Ultrasonik cihaz ile ağız ve diş bakımı",
                    SureDakika = 45,
                    Ucret = 1500m,
                    KlinikId = klinik.Id
                };

                context.Hizmetler.AddRange(muayene, asi, disTemizligi);
                await context.SaveChangesAsync();

                string vetEmail = "veteriner@sakarya.edu.tr";
                if (await userManager.FindByEmailAsync(vetEmail) == null)
                {
                    var vetKullanici = new AppUser
                    {
                        UserName = vetEmail,
                        Email = vetEmail,
                        Ad = "Ahmet",
                        Soyad = "Yılmaz",
                        EmailConfirmed = true
                    };

                    var vetSonuc = await userManager.CreateAsync(vetKullanici, "sau");
                    if (vetSonuc.Succeeded)
                    {
                        await userManager.AddToRoleAsync(vetKullanici, "Veteriner");

                        var veteriner = new VeterinerHekim
                        {
                            Ad = "Ahmet",
                            Soyad = "Yılmaz",
                            UzmanlikAlani = "Küçük Hayvan ve İç Hastalıkları",
                            AppUserId = vetKullanici.Id,
                            KlinikId = klinik.Id,
                            VerebildigiHizmetler = new List<Hizmet> { muayene, asi, disTemizligi }
                        };


                        // Hekim hafta içi 09:00-17:00 çalışır
                        DayOfWeek[] haftaIci =
                        {
                            DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
                            DayOfWeek.Thursday, DayOfWeek.Friday
                        };

                        foreach (var gun in haftaIci)
                        {
                            veteriner.MusaitlikSaatleri.Add(new HekimMusaitlik
                            {
                                Gun = gun,
                                BaslangicSaati = new TimeOnly(9, 0),
                                BitisSaati = new TimeOnly(17, 0)
                            });
                        }

                        context.VeterinerHekimler.Add(veteriner);

                        // Bu hekim aynı zamanda klinik sahibi
                        klinik.SahipUserId = vetKullanici.Id;

                        await context.SaveChangesAsync();
                    }
                }
            }

            // Diğer örnek veriler (OrnekVeriler.cs)
            await OrnekVeriler.EkleAsync(context, userManager);

        }
    }
}