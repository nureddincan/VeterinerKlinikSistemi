using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Models.Entities;

namespace VeterinerKlinikSistemi.Data
{
    public static class DbSeeder // Veritabanını başlangıç verileriyle doldurmak için kullanılan yardımcı sınıf
    {
        public static async Task TohumlaAsync(IServiceProvider hizmetSaglayici) // Veritabanını başlangıç verileriyle doldurmak için kullanılan asenkron yöntem. Asenkron olarak çalışır ve veritabanı işlemlerini engellemeden gerçekleştirir. 
        {
            using var kapsam = hizmetSaglayici.CreateScope(); // Yeni bir hizmet kapsamı oluşturur. Bu, bağımlılıkların yaşam süresini yönetmek ve belirli bir işlem için gerekli hizmetleri almak için kullanılır.
            var context = kapsam.ServiceProvider.GetRequiredService<ApplicationDbContext>(); // ApplicationDbContext türünde bir hizmeti alır. Bu, veritabanı işlemlerini gerçekleştirmek için kullanılan Entity Framework Core bağlamını temsil eder.
            var userManager = kapsam.ServiceProvider.GetRequiredService<UserManager<AppUser>>(); // UserManager<AppUser> türünde bir hizmeti alır. Bu, kullanıcı yönetimi işlemlerini gerçekleştirmek için kullanılan ASP.NET Core Identity'nin bir parçasıdır. Kullanıcı oluşturma, silme, şifre yönetimi gibi işlemleri sağlar.
            var roleManager = kapsam.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>(); // RoleManager<IdentityRole> türünde bir hizmeti alır. Bu, rol yönetimi işlemlerini gerçekleştirmek için kullanılan ASP.NET Core Identity'nin bir parçasıdır. Rol oluşturma, silme ve rol atama gibi işlemleri sağlar.

            // Bekleyen migration varsa otomatik uygula
            await context.Database.MigrateAsync(); // Veritabanında bekleyen migration'ları uygular. Bu, veritabanı şemasını güncel tutmak için kullanılır ve uygulamanın çalışması için gerekli tabloların ve ilişkilerin oluşturulmasını sağlar. 

            // 1. Sistemdeki 3 temel rolü oluştur
            string[] roller = { "Admin", "Veteriner", "Uye" };
            foreach (var rolAdi in roller)
            {
                if (!await roleManager.RoleExistsAsync(rolAdi))
                {
                    await roleManager.CreateAsync(new IdentityRole(rolAdi));
                }
            }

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

                var sonuc = await userManager.CreateAsync(adminKullanici, "sau");
                if (sonuc.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminKullanici, "Admin");
                }
            }

            // 3. Örnek Klinik ve Hizmetler (Veritabanı boşsa eklenir)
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

                // 4. Örnek Veteriner Hekim hesabı ve çalışma saatleri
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


                        // Hafta içi 09:00 - 17:00 arası müsaitlik tanımla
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

                        // Örnek veteriner eklendikten hemen sonra:
                        klinik.SahipUserId = vetKullanici.Id;

                        await context.SaveChangesAsync();
                    }
                }
            }

            // 5. Daha fazla örnek veri (klinik, hekim, hizmet, üye, evcil hayvan, aşı)
            await OrnekVeriler.EkleAsync(context, userManager);

        }
    }
}