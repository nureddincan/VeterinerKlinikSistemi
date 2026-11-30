# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

## Proje Hakkında

Bu proje, ASP.NET Core MVC (.NET 10) ve PostgreSQL kullanılarak geliştirilen; veteriner kliniklerini, hekim müsaitliklerini, evcil hayvan aşı takvimlerini ve randevu süreçlerini yöneten, aynı zamanda REST API ve MCP (Model Context Protocol) sunucusu barındıran bir web uygulamasıdır. Veritabanı **Code-First** yaklaşımıyla geliştirilmiştir.

## 📐 Veritabanı Tasarımı (ER Diyagramı)

Projenin veritabanı mimarisi, **Crow's Foot** notasyonu kullanılarak tasarlanmıştır.
![VBD]()

## 📋 İş Kuralları ve Veritabanı Mantığı

Veritabanı, aşağıdaki 30 temel iş kuralına sadık kalınarak tasarlanmıştır:

<details>
<summary><strong>İş Kurallarını Görüntülemek İçin Tıklayınız</strong></summary>

1. Kliniklerin klinik ID’si, klinik adı, adresi, telefon numarası, açılış saati ve kapanış saati bilgileri mevcuttur.
2. Hizmetlerin hizmet ID’si, hizmet adı, açıklaması, süresi (dakika) ve ücreti bilgileri mevcuttur.
3. Kullanıcıların (AppUser) kullanıcı ID’si, adı, soyadı, e-posta adresi, kullanıcı adı, telefon numarası ve parola bilgileri mevcuttur.
4. Rollerin (IdentityRole) rol ID’si ve rol adı (Admin, Veteriner, Uye) bilgileri mevcuttur.
5. Veteriner Hekimlerin veteriner hekim ID’si, adı, soyadı ve uzmanlık alanı bilgileri mevcuttur.
6. Hekim Müsaitliklerinin müsaitlik ID’si, haftanın günü, başlangıç saati ve bitiş saati bilgileri mevcuttur.
7. Evcil Hayvanların evcil hayvan ID’si, adı, türü, ırkı, doğum tarihi, kilosu ve isteğe bağlı fotoğraf bağlantısı bilgileri mevcuttur.
8. Aşı Kayıtlarının aşı kayıt ID’si, aşı adı, yapıldığı tarih ve isteğe bağlı sonraki doz tarihi bilgileri mevcuttur.
9. Randevuların randevu ID’si, randevu başlangıç tarihi/saati, randevu bitiş tarihi/saati, randevu durumu (Bekliyor, Onaylandi, Reddedildi, Tamamlandi, IptalEdildi), randevu ücreti, süresi (dakika) ve isteğe bağlı muayene notu bilgileri mevcuttur.
10. Randevunun ücreti ve süresi seçilen hizmete göre belirlenir.
11. Randevu bitiş zamanı, randevu başlangıç zamanına hizmet süresinin eklenmesiyle hesaplanır.
12. Bir hizmet yalnızca bir kliniğe ait olabilir. Bir klinikte en az bir en çok çok sayıda hizmet bulunabilir.
13. Bir veteriner hekim yalnızca bir klinikte görev yapabilir. Bir klinikte en az bir en çok çok sayıda veteriner hekim çalışabilir.
14. Bir kullanıcının en az bir en çok çok sayıda rolü olabilir. Bir rol en az sıfır en çok çok sayıda kullanıcıya atanabilir. (Çoktan-çoka ilişki; AspNetUserRoles ara tablosu ile çözülür.)
15. Bir veteriner hekim yalnızca bir kullanıcı hesabına (AppUser) bağlıdır. Bir kullanıcı hesabının en az sıfır en çok bir veteriner hekim profili olabilir. (Bire-bir ilişki; yalnızca Veteriner rolündeki kullanıcıların hekim kaydı bulunur.)
16. Bir veteriner hekim en az sıfır en çok çok sayıda hizmet verebilir. Bir hizmet en az sıfır en çok çok sayıda veteriner hekim tarafından verilebilir. (Çoktan-çoka ilişki; VeterinerHizmetler ara tablosu ile çözülür.)
17. Bir veteriner hekimin en az sıfır en çok çok sayıda müsaitlik kaydı olabilir. Bir müsaitlik kaydı yalnızca bir veteriner hekime aittir.
18. Bir veteriner hekime bağlı olmayan müsaitlik kaydı bulunamaz. (Zayıf varlık / zorunlu sahiplik ilişkisi.)
19. Bir hekimin müsaitlik saatleri, bağlı olduğu kliniğin açılış ve kapanış saatleri dışında olamaz.
20. Bir kullanıcının (Uye) en az sıfır en çok çok sayıda evcil hayvanı olabilir. Bir evcil hayvan yalnızca bir kullanıcıya (hayvan sahibine) aittir.
21. Bir kullanıcıya bağlı olmayan evcil hayvan kaydı bulunamaz.
22. Bir evcil hayvanın en az sıfır en çok çok sayıda aşı kaydı olabilir. Bir aşı kaydı yalnızca bir evcil hayvana aittir.
23. Bir evcil hayvana bağlı olmayan aşı kaydı bulunamaz.
24. Bir evcil hayvan en az sıfır en çok çok sayıda randevuya sahip olabilir. Bir randevuda yalnızca bir evcil hayvan bulunur.
25. Bir hizmet en az sıfır en çok çok sayıda randevuda yer alabilir. Bir randevuda yalnızca bir hizmet bulunur.
26. Bir veteriner hekim en az sıfır en çok çok sayıda randevuya atanabilir. Bir randevuda yalnızca bir veteriner hekim bulunur.
27. Bir veteriner hekim, aynı tarih ve saat aralığında durumu Bekliyor veya Onaylandi olan birden fazla randevuya sahip olamaz.
28. Bir randevu, yalnızca ilgili veteriner hekimin o günkü müsaitlik saatleri içerisinde ve hekimin verebildiği hizmetler kapsamında oluşturulabilir.
29. Bir kullanıcı (Uye), yalnızca kendisine ait evcil hayvanlar için randevu oluşturabilir ve yalnızca kendi hayvanlarının kayıtlarını görüntüleyebilir.
30. Bir veteriner hekim, yalnızca kendisine atanmış randevuların durumunu güncelleyebilir ve muayene notu girebilir.

</details>

## 🗂️ İlişkisel Şema (Metinsel Gösterim)

```text
1. AspNetUsers(**Id: varchar**, Ad: varchar, Soyad: varchar, Email: varchar, UserName: varchar, PhoneNumber: varchar, PasswordHash: text)
2. AspNetRoles(**Id: varchar**, Name: varchar)
3. AspNetUserRoles(**UserId: varchar [FK -> AspNetUsers.Id]**, **RoleId: varchar [FK -> AspNetRoles.Id]**)
4. Klinikler(**Id**: int, Ad: varchar, Adres: varchar, Telefon: varchar, AcilisSaati: time, KapanisSaati: time)
5. Hizmetler(**Id: int**, Ad: varchar, Aciklama: varchar, SureDakika: int, Ucret: decimal, KlinikId: int [FK -> Klinikler.Id])
6. VeterinerHekimler(**Id: int**, Ad: varchar, Soyad: varchar, UzmanlikAlani: varchar, AppUserId: varchar [FK -> AspNetUsers.Id], KlinikId: int [FK -> Klinikler.Id])
7. VeterinerHizmetler(**VerebildigiHizmetlerId: int [FK -> Hizmetler.Id]**, **VeterinerHekimlerId: int [FK -> VeterinerHekimler.Id]**)
8. HekimMusaitlikleri(**Id: int**, Gun: int, BaslangicSaati: time, BitisSaati: time, VeterinerHekimId: int [FK -> VeterinerHekimler.Id])
9. EvcilHayvanlar(**Id: int**, Ad: varchar, Tur: varchar, Irk: varchar, DogumTarihi: date, Kilo: decimal, FotoUrl: varchar, SahipId: varchar [FK -> AspNetUsers.Id])
10. AsiKayitlari(**Id: int**, AsiAdi: varchar, YapildigiTarih: date, SonrakiDozTarihi: date, VeterinerOnayliMi: bool EvcilHayvanId: int [FK -> EvcilHayvanlar.Id])
11. Randevular(**Id: int**, RandevuBaslangic: timestamptz, RandevuBitis: timestamptz, Durum: int, Ucret: decimal, SureDakika: int, MuayeneNotu: varchar, EvcilHayvanId: int [FK -> EvcilHayvanlar.Id], HizmetId: int [FK -> Hizmetler.Id], VeterinerHekimId: int [FK -> VeterinerHekimler.Id])
```

## 🛠️ Kullanılan Teknolojiler

- **Programlama Dili:** C# (.NET 10 LTS)
- **Web Çatısı (Framework):** ASP.NET Core MVC, ASP.NET Core Web API (RESTful)
- **Arayüz (Frontend):** HTML5, CSS3, Bootstrap 5, JavaScript, Razor View Engine, jQuery Validation
- **Veritabanı:** PostgreSQL
- **ORM ve Veri Erişimi:** Entity Framework Core (Code First, Migration), LINQ, Npgsql (`Npgsql.EntityFrameworkCore.PostgreSQL`)
- **Kimlik Doğrulama ve Yetkilendirme:** ASP.NET Core Identity (Rol Tabanlı Erişim Kontrolü)
- **Yapay Zekâ / Protokol Entegrasyonu:** Model Context Protocol (`ModelContextProtocol.AspNetCore`)
- **Geliştirme ve Yönetim Araçları:** Visual Studio Code, pgAdmin 4, Git & GitHub, .NET User Secrets
