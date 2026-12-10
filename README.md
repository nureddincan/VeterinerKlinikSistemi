# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

- B231210041 - Nureddin Can ERDEĞER
- 1.Öğretim B Grubu

## Proje Hakkında

Bu proje, ASP.NET Core MVC (.NET 10) ve PostgreSQL kullanılarak geliştirilen; veteriner kliniklerini, hekim müsaitliklerini, evcil hayvan aşı takvimlerini ve randevu süreçlerini yöneten, aynı zamanda REST API ve MCP (Model Context Protocol) sunucusu barındıran bir web uygulamasıdır. Veritabanı **Code-First** yaklaşımıyla geliştirilmiştir.

## 📐 Veritabanı Tasarımı (ER Diyagramı)

Projenin veritabanı mimarisi, **Crow's Foot** notasyonu kullanılarak tasarlanmıştır.

![VBD](VeterinerKlinikVBD.jpg)

## 📋 İş Kuralları ve Veritabanı Mantığı

Veritabanı, aşağıdaki 36 temel iş kuralına sadık kalınarak tasarlanmıştır:

<details>
<summary><strong>İş Kurallarını Görüntülemek İçin Tıklayınız</strong></summary>

1. Kliniklerin klinik ID’si, klinik adı, adresi, telefon numarası, açılış saati ve kapanış saati ve isteğe bağlı klinik sahibi kullanıcı ID’si bilgileri mevcuttur.
2. Hizmetlerin hizmet ID’si, hizmet adı, açıklaması, süresi (dakika) ve ücreti bilgileri mevcuttur.
3. Kullanıcıların (AppUser) kullanıcı ID’si, adı, soyadı, e-posta adresi, kullanıcı adı, telefon numarası ve parola bilgileri mevcuttur.
4. Rollerin (IdentityRole) rol ID’si ve rol adı (Admin, Veteriner, Uye) bilgileri mevcuttur.
5. Veteriner Hekimlerin veteriner hekim ID’si, adı, soyadı ve uzmanlık alanı bilgileri mevcuttur.
6. Hekim Müsaitliklerinin müsaitlik ID’si, haftanın günü, başlangıç saati ve bitiş saati bilgileri mevcuttur.
7. Evcil Hayvanların evcil hayvan ID’si, adı, türü, ırkı, doğum tarihi, kilosu ve isteğe bağlı fotoğraf bağlantısı bilgileri mevcuttur.
8. Aşı Kayıtlarının aşı kayıt ID’si, aşı adı, yapıldığı tarih ve isteğe bağlı sonraki doz tarihi ve klinik onay durumu bilgileri mevcuttur.
9. Randevuların randevu ID’si, randevu başlangıç tarihi/saati, randevu bitiş tarihi/saati, randevu durumu (Bekliyor, Onaylandi, Reddedildi, Tamamlandi, IptalEdildi), randevu ücreti, süresi (dakika) ve isteğe bağlı muayene notu bilgileri mevcuttur.
10. Klinik Davetlerinin davet ID’si, benzersiz davet anahtarı (Token), davet edilen e-posta adresi, uzmanlık alanı, seçili hizmetler (JSON), çalışma saatleri (JSON), davet durumu (Bekliyor, KabulEdildi, IptalEdildi), oluşturulma tarihi ve son geçerlilik tarihi bilgileri mevcuttur.
11. Randevunun ücreti ve süresi seçilen hizmete göre belirlenir.
12. Randevu bitiş zamanı, randevu başlangıç zamanına hizmet süresinin eklenmesiyle hesaplanır.
13. Bir hizmet yalnızca bir kliniğe ait olabilir. Bir klinikte en az bir en çok çok sayıda hizmet bulunabilir.
14. Bir veteriner hekim yalnızca bir klinikte görev yapabilir. Bir klinikte en az sıfır(davet aşamasında) en çok çok sayıda veteriner hekim çalışabilir.
15. Bir kullanıcının en az bir en çok çok sayıda rolü olabilir. Bir rol en az sıfır en çok çok sayıda kullanıcıya atanabilir. (Çoktan-çoka ilişki; AspNetUserRoles ara tablosu ile çözülür.)
16. Bir kullanıcının (AppUser) en az sıfır en çok çok sayıda kliniğin sahibi (SahipUserId) olabilir. Bir kliniğin en fazla bir sahibi bulunabilir.
17. Bir veteriner hekim yalnızca bir kullanıcı hesabına (AppUser) bağlıdır. Bir kullanıcı hesabının en az sıfır en çok bir veteriner hekim profili olabilir. (Bire-bir ilişki; yalnızca Veteriner rolündeki kullanıcıların hekim kaydı bulunur.)
18. Bir veteriner hekim en az sıfır en çok çok sayıda hizmet verebilir. Bir hizmet en az sıfır en çok çok sayıda veteriner hekim tarafından verilebilir. (Çoktan-çoka ilişki; VeterinerHizmetler ara tablosu ile çözülür.)
19. Bir veteriner hekimin en az sıfır en çok çok sayıda müsaitlik kaydı olabilir. Bir müsaitlik kaydı yalnızca bir veteriner hekime aittir.
20. Bir veteriner hekime bağlı olmayan müsaitlik kaydı bulunamaz. (Zayıf varlık / zorunlu sahiplik ilişkisi.)
21. Bir hekimin müsaitlik saatleri, bağlı olduğu kliniğin açılış ve kapanış saatleri dışında olamaz.
22. Bir klinikte en az sıfır en çok çok sayıda hekim daveti (KlinikDavetler) oluşturulabilir. Bir davet kaydı yalnızca bir kliniğe aittir ve kliniğe bağlı olmayan davet kaydı bulunamaz.
23. Bir klinik daveti yalnızca davet edilen e-posta adresine sahip kullanıcı tarafından ve son geçerlilik süresi dolmadan kabul edilebilir; kabul edildiğinde kullanıcıya otomatik Veteriner rolü ve hekim profili tanımlanır.
24. Bir kullanıcının (Uye) en az sıfır en çok çok sayıda evcil hayvanı olabilir. Bir evcil hayvan yalnızca bir kullanıcıya (hayvan sahibine) aittir.
25. Bir kullanıcıya bağlı olmayan evcil hayvan kaydı bulunamaz.
26. Bir evcil hayvanın en az sıfır en çok çok sayıda aşı kaydı olabilir. Bir aşı kaydı yalnızca bir evcil hayvana aittir.
27. Bir evcil hayvana bağlı olmayan aşı kaydı bulunamaz.
28. Klinik onaylı resmi aşı kayıtları (VeterinerOnayliMi = true) yalnızca veteriner hekim tarafından oluşturulabilir ve düzenlenebilir; hekim bu işlemi yalnızca kendisine atanmış randevudaki hasta için yapabilir. Bu kayıtlar hayvan sahibi tarafından düzenlenemez ve silinemez. Hayvan sahibi yalnızca kendi beyanına dayalı (VeterinerOnayliMi = false) geçmiş aşı kayıtlarını ekleyebilir, düzenleyebilir ve silebilir; sonraki doz tarihini yalnızca veteriner hekim belirleyebilir.
29. Bir evcil hayvan en az sıfır en çok çok sayıda randevuya sahip olabilir. Bir randevuda yalnızca bir evcil hayvan bulunur.
30. Bir hizmet en az sıfır en çok çok sayıda randevuda yer alabilir. Bir randevuda yalnızca bir hizmet bulunur.
31. Bir veteriner hekim en az sıfır en çok çok sayıda randevuya atanabilir. Bir randevuda yalnızca bir veteriner hekim bulunur.
32. Bir veteriner hekim, aynı tarih ve saat aralığında durumu Bekliyor veya Onaylandi olan birden fazla randevuya sahip olamaz.
33. Bir randevu, yalnızca ilgili veteriner hekimin o günkü müsaitlik saatleri içerisinde ve hekimin verebildiği hizmetler kapsamında oluşturulabilir.
34. Bir kullanıcı (Uye), yalnızca kendisine ait evcil hayvanlar için randevu oluşturabilir ve yalnızca kendi hayvanlarının kayıtlarını görüntüleyebilir.
35. Bir veteriner hekim, yalnızca kendisine atanmış randevuların durumunu güncelleyebilir ve muayene notu girebilir. klinik ayarlarını ve personel davetlerini ise yalnızca ilgili kliniğin sahibi (SahipUserId) yönetebilir.
36. Bir kullanıcı (Uye), yalnızca kendisine ait, başlangıç zamanı geçmemiş ve durumu Bekliyor veya Onaylandi olan randevularını düzenleyebilir. Düzenlenen randevu 32 ve 33. kurallara göre yeniden doğrulanır (randevunun kendi eski saati çakışma sayılmaz), ücreti ve süresi seçilen hizmete göre yeniden belirlenir ve durumu tekrar Bekliyor olur.

</details>

## 🗂️ İlişkisel Şema (Metinsel Gösterim)

```text
1. AspNetUsers(**Id: varchar**, Ad: varchar, Soyad: varchar, Email: varchar, UserName: varchar, PhoneNumber: varchar, PasswordHash: text)
2. AspNetRoles(**Id: varchar**, Name: varchar)
3. AspNetUserRoles(**UserId: varchar [FK -> AspNetUsers.Id]**, **RoleId: varchar [FK -> AspNetRoles.Id]**)
4. Klinikler(**Id**: int, Ad: varchar, Adres: varchar, Telefon: varchar, AcilisSaati: time, KapanisSaati: time, SahipUserId: [FK -> AspNetUsers.Id])
5. Hizmetler(**Id: int**, Ad: varchar, Aciklama: varchar, SureDakika: int, Ucret: decimal, KlinikId: int [FK -> Klinikler.Id])
6. VeterinerHekimler(**Id: int**, Ad: varchar, Soyad: varchar, UzmanlikAlani: varchar, AppUserId: varchar [FK -> AspNetUsers.Id], KlinikId: int [FK -> Klinikler.Id])
7. VeterinerHizmetler(**VerebildigiHizmetlerId: int [FK -> Hizmetler.Id]**, **VeterinerHekimlerId: int [FK -> VeterinerHekimler.Id]**)
8. HekimMusaitlikleri(**Id: int**, Gun: int, BaslangicSaati: time, BitisSaati: time, VeterinerHekimId: int [FK -> VeterinerHekimler.Id])
9. EvcilHayvanlar(**Id: int**, Ad: varchar, Tur: varchar, Irk: varchar, DogumTarihi: date, Kilo: decimal, FotoUrl: varchar, SahipId: varchar [FK -> AspNetUsers.Id])
10. AsiKayitlari(**Id: int**, AsiAdi: varchar, YapildigiTarih: date, SonrakiDozTarihi: date, VeterinerOnayliMi: bool, EvcilHayvanId: int [FK -> EvcilHayvanlar.Id])
11. Randevular(**Id: int**, RandevuBaslangic: timestamptz, RandevuBitis: timestamptz, Durum: int, Ucret: decimal, SureDakika: int, MuayeneNotu: varchar, EvcilHayvanId: int [FK -> EvcilHayvanlar.Id], HizmetId: int [FK -> Hizmetler.Id], VeterinerHekimId: int [FK -> VeterinerHekimler.Id])
12. KlinikDavetler(**Id: int**, Token: varchar [UK], DavetEdilenEmail: varchar, UzmanlikAlani: varchar, SeciliHizmetIdlerJson: text, CalismaSaatleriJson: text, Durum: int, OlusturulmaTarihiUtc: timestamptz, SonGecerlilikTarihiUtc: timestamptz, DavetEdenUserId: varchar, KlinikId: int [FK -> Klinikler.Id])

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

## 🚀 Kurulum

### Ön Gereksinimler

- .NET 10.0 SDK
- PostgreSQL (16 veya üzeri)
- (İsteğe bağlı — yalnızca MCP sunucusunu test etmek için) Node.js / npm

1.  Terminali açıp depoyu klonlayın ve proje dizinine girin:

    ```bash
    git clone https://github.com/nureddincan/VeterinerKlinikSistemi.git
    ```

    ```bash
    cd VeterinerKlinikSistemi
    ```

2.  Gizli Ayarları (User Secrets) Tanımlayın

    Güvenlik gereği PostgreSQL şifresi GitHub deposunda yer almaz. Proje klasöründe terminali açıp yerel gizli anahtarları tanımlayın (bağlantı dizesi anahtar adını Program.cs dosyanızdaki GetConnectionString(...) değerine göre — VarsayilanBaglanti — kullanın):

    ```bash
    dotnet user-secrets init
    ```

    ```bash
    dotnet user-secrets set "ConnectionStrings:VarsayilanBaglanti" "Host=localhost;Port=5432;Database=VeterinerKlinikDb;Username=postgres;Password=POSTGRES_SIFRENIZ"
    ```

3.  Uygulamayı ve Veritabanını Başlatın

    Uygulama başlangıcında çalışan DbSeeder sınıfı, bekleyen EF Core migration dosyalarını (MigrateAsync) otomatik olarak PostgreSQL'e uygular; tabloları, rolleri (Admin, Veteriner, Uye) ve örnek klinik/hekim verilerini kendisi oluşturur. Bağımlılıkları yükleyip uygulamayı başlatmak için şu komutu çalıştırın:

    ```bash
    dotnet restore
    ```

    ```bash
    dotnet run
    ```

    (İsterseniz dotnet run öncesinde dotnet ef database update komutuyla tabloları manuel olarak da oluşturabilirsiniz.)

4.  Tarayıcıdan Erişim ve Test Hesapları

    Terminal çıktısında görünen http://localhost:<PORT> adresini tarayıcıda açın. Veritabanı ilk kez oluşturulduğunda aşağıdaki varsayılan hesaplarla giriş yapabilir veya Kayıt Ol ekranından yeni bir hayvan sahibi (Uye) hesabı açabilirsiniz:
    - Admin: b231210041@sakarya.edu.tr (DbSeeder.cs içinde değiştirebilirsiniz.) — Parola: sau
    - Örnek Veteriner / Klinik Sahibi: veteriner@sakarya.edu.tr — Parola: sau

5.  Uygulama, yapay zekâ asistanlarının çağırabileceği bir MCP sunucusu içerir.
    - **Adres:** `http://localhost:5273/mcp` (Streamable HTTP)
    - **Yetkilendirme:** Her üye "MCP Anahtarım" sayfasından kişisel anahtar üretir ve `X-Mcp-Api-Key` başlığıyla gönderir. Araçlarda kişisel veriler yalnızca anahtarın sahibine aittir.

    | Araç                 | Parametreler                                                                           | Açıklama                                            |
    | -------------------- | -------------------------------------------------------------------------------------- | --------------------------------------------------- |
    | `klinikleri_listele` | `arama` (isteğe bağlı)                                                                 | Klinikler ve hizmetleri (ID, süre, ücret)           |
    | `uygun_saatler`      | `hizmetId`, `tarih`                                                                    | O gün boş hekimler ve saatleri                      |
    | `asi_takvimi`        | –                                                                                      | Üyenin hayvanları ve aşı kayıtları                  |
    | `randevu_olustur`    | `evcilHayvanId`, `klinikId`, `hizmetId`, `veterinerHekimId`, `tarih`, `baslangicSaati` | "Bekliyor" durumunda randevu oluşturur (veri yazar) |
    | `randevularim`       | –                                                                                      | Üyenin randevuları                                  |

    ### MCP Inspector ile test
    1. `dotnet run --launch-profile http`
    2. `npx @modelcontextprotocol/inspector`
    3. Transport: **Streamable HTTP**, URL: `http://localhost:5273/mcp`
    4. Özel başlık olarak `X-Mcp-Api-Key` ve anahtarınızı ekleyip bağlanın.

    ### VS Code ile kullanım

    `.vscode/mcp.json` dosyasını oluşturun:

    ```json
    {
      "inputs": [
        {
          "type": "promptString",
          "id": "mcp-anahtari",
          "description": "MCP anahtarınız",
          "password": true
        }
      ],
      "servers": {
        "veteriner-klinik": {
          "type": "http",
          "url": "http://localhost:5273/mcp",
          "headers": { "X-Mcp-Api-Key": "${input:mcp-anahtari}" }
        }
      }
    }
    ```

    Sunucuyu başlatıp sohbette (Agent modu) örneğin "Pamuk'un bir sonraki aşısı ne zaman?" diye sorun.
