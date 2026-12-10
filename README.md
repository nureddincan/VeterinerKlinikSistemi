# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

- **Öğrenci No:** B231210041
- **Ad Soyad:** Nureddin Can ERDEĞER
- **Ders Grubu:** 1. Öğretim B Grubu
- **GitHub:** https://github.com/nureddincan/VeterinerKlinikSistemi

![Ana sayfa](docs/Ana_Sayfa.png)

## İçindekiler

- [Proje Hakkında](#proje-hakkında)
- [Özellikler](#özellikler)
- [Kullanılan Teknolojiler](#kullanılan-teknolojiler)
- [Veritabanı Tasarımı](#veritabanı-tasarımı)
- [Kurulum](#kurulum)
- [Test Hesapları](#test-hesapları)
- [Ekran Görüntüleri](#ekran-görüntüleri)
- [REST API](#rest-api)
- [MCP Sunucusu](#mcp-sunucusu)

## Proje Hakkında

Bu proje; veteriner kliniklerini, hekim müsaitliklerini, evcil hayvanların aşı takvimini ve randevu süreçlerini yöneten bir web uygulamasıdır. ASP.NET Core MVC (.NET 10) ve PostgreSQL ile geliştirilmiştir. Web arayüzünün yanında bir **REST API** ve yapay zekâ asistanlarının kullanabildiği bir **MCP (Model Context Protocol) sunucusu** içerir. Veritabanı **Code-First** yaklaşımıyla oluşturulmuştur.

## Özellikler

| Rol | Yapabildikleri |
|---|---|
| **Ziyaretçi** | Klinikleri, hizmetleri ve ücretleri inceler, arar |
| **Üye** | Evcil hayvan ve geçmiş aşı kaydı ekler; randevu alır, erteler, iptal eder; MCP anahtarı üretir |
| **Veteriner** | Randevu onaylar veya reddeder; muayene notu ve klinik onaylı aşı kaydı girer |
| **Klinik Sahibi** (Veteriner) | Klinik bilgilerini ve hizmetleri yönetir; hekim davet eder |
| **Admin** | Klinik, hizmet ve veteriner hekim kayıtlarını yönetir |

**Öne çıkan kurallar**

- Bir hekime aynı saat aralığında iki aktif randevu verilemez. Bu hem uygulamada hem de PostgreSQL kısıtı (`EXCLUDE`) ile veritabanında denetlenir.
- Randevular yalnızca hekimin çalışma saatleri içinde ve verdiği hizmetler için alınabilir.
- Üye yalnızca kendi hayvanlarını ve randevularını görebilir.
- Web, REST API ve MCP aynı servis katmanını kullandığı için aynı kurallar her yerde geçerlidir.

## Kullanılan Teknolojiler

- **Programlama Dili:** C# (.NET 10 LTS)
- **Web Çatısı:** ASP.NET Core MVC, ASP.NET Core Web API
- **Arayüz:** HTML5, CSS3, Bootstrap 5, JavaScript, Razor, jQuery Validation
- **Veritabanı:** PostgreSQL
- **Veri Erişimi:** Entity Framework Core (Code First, Migration), LINQ, Npgsql
- **Kimlik Doğrulama ve Yetkilendirme:** ASP.NET Core Identity (rol tabanlı)
- **Yapay Zekâ Entegrasyonu:** Model Context Protocol (`ModelContextProtocol.AspNetCore`)
- **Araçlar:** Visual Studio Code, pgAdmin 4, Git ve GitHub, .NET User Secrets

## Veritabanı Tasarımı

ER diyagramı **Crow's Foot** notasyonuyla çizilmiştir.

![ER diyagramı](docs/VeterinerKlinikVBD.jpg)

<details>
<summary><strong>İş kuralları (36 madde)</strong></summary>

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
35. Bir veteriner hekim, yalnızca kendisine atanmış randevuların durumunu güncelleyebilir ve muayene notu girebilir. Klinik ayarlarını ve personel davetlerini ise yalnızca ilgili kliniğin sahibi (SahipUserId) yönetebilir.
36. Bir kullanıcı (Uye), yalnızca kendisine ait, başlangıç zamanı geçmemiş ve durumu Bekliyor veya Onaylandi olan randevularını düzenleyebilir. Düzenlenen randevu 32 ve 33. kurallara göre yeniden doğrulanır (randevunun kendi eski saati çakışma sayılmaz), ücreti ve süresi seçilen hizmete göre yeniden belirlenir ve durumu tekrar Bekliyor olur.

</details>

<details>
<summary><strong>İlişkisel şema (metinsel gösterim)</strong></summary>

```text
1. AspNetUsers(Id: varchar [PK], Ad: varchar, Soyad: varchar, Email: varchar, UserName: varchar, PhoneNumber: varchar, PasswordHash: text)
2. AspNetRoles(Id: varchar [PK], Name: varchar)
3. AspNetUserRoles(UserId: varchar [PK, FK -> AspNetUsers.Id], RoleId: varchar [PK, FK -> AspNetRoles.Id])
4. Klinikler(Id: int [PK], Ad: varchar, Adres: varchar, Telefon: varchar, AcilisSaati: time, KapanisSaati: time, SahipUserId: varchar [FK -> AspNetUsers.Id])
5. Hizmetler(Id: int [PK], Ad: varchar, Aciklama: varchar, SureDakika: int, Ucret: decimal, KlinikId: int [FK -> Klinikler.Id])
6. VeterinerHekimler(Id: int [PK], Ad: varchar, Soyad: varchar, UzmanlikAlani: varchar, AppUserId: varchar [FK -> AspNetUsers.Id], KlinikId: int [FK -> Klinikler.Id])
7. VeterinerHizmetler(VerebildigiHizmetlerId: int [PK, FK -> Hizmetler.Id], VeterinerHekimlerId: int [PK, FK -> VeterinerHekimler.Id])
8. HekimMusaitlikleri(Id: int [PK], Gun: int, BaslangicSaati: time, BitisSaati: time, VeterinerHekimId: int [FK -> VeterinerHekimler.Id])
9. EvcilHayvanlar(Id: int [PK], Ad: varchar, Tur: varchar, Irk: varchar, DogumTarihi: date, Kilo: decimal, FotoUrl: varchar, SahipId: varchar [FK -> AspNetUsers.Id])
10. AsiKayitlari(Id: int [PK], AsiAdi: varchar, YapildigiTarih: date, SonrakiDozTarihi: date, VeterinerOnayliMi: bool, EvcilHayvanId: int [FK -> EvcilHayvanlar.Id])
11. Randevular(Id: int [PK], RandevuBaslangic: timestamptz, RandevuBitis: timestamptz, Durum: int, Ucret: decimal, SureDakika: int, MuayeneNotu: varchar, EvcilHayvanId: int [FK -> EvcilHayvanlar.Id], HizmetId: int [FK -> Hizmetler.Id], VeterinerHekimId: int [FK -> VeterinerHekimler.Id])
12. KlinikDavetler(Id: int [PK], Token: varchar [UK], DavetEdilenEmail: varchar, UzmanlikAlani: varchar, SeciliHizmetIdlerJson: text, CalismaSaatleriJson: text, Durum: int, OlusturulmaTarihiUtc: timestamptz, SonGecerlilikTarihiUtc: timestamptz, DavetEdenUserId: varchar, KlinikId: int [FK -> Klinikler.Id])
```

</details>

## Kurulum

**Gereksinimler:** .NET 10 SDK, PostgreSQL 16 veya üzeri. MCP sunucusunu MCP Inspector ile denemek için ayrıca Node.js.

**1. Depoyu klonlayın**

```bash
git clone https://github.com/nureddincan/VeterinerKlinikSistemi.git
cd VeterinerKlinikSistemi
```

**2. Bağlantı dizesini tanımlayın**

Veritabanı parolası depoda tutulmaz, .NET User Secrets ile tanımlanır:

```bash
dotnet user-secrets set "ConnectionStrings:VarsayilanBaglanti" "Host=localhost;Port=5432;Database=VeterinerKlinikDb;Username=postgres;Password=POSTGRES_SIFRENIZ"
```

**3. Uygulamayı çalıştırın**

```bash
dotnet run --launch-profile http
```

Uygulama `http://localhost:5273` adresinde açılır. İlk açılışta migration'lar otomatik uygulanır; roller, admin hesabı ve örnek veriler eklenir.

## Test Hesapları

Tüm hesapların parolası: `sau`

| E-posta | Rol | Klinik / Hayvanlar |
|---|---|---|
| `b231210041@sakarya.edu.tr` | Admin | – |
| `veteriner@sakarya.edu.tr` | Veteriner (klinik sahibi) | Sakarya Pati |
| `zeynep.kaya@example.com` | Veteriner | Sakarya Pati |
| `mehmet.aydin@example.com` | Veteriner (klinik sahibi) | Adapazarı Dostlar |
| `selin.arslan@example.com` | Veteriner | Adapazarı Dostlar |
| `burak.sahin@example.com` | Veteriner (klinik sahibi) | Erenler Yaşam |
| `elif.celik@example.com` | Veteriner | Erenler Yaşam |
| `ayse.demir@example.com` | Üye | Pamuk, Karabaş |
| `can.ozturk@example.com` | Üye | Zeytin |
| `merve.koc@example.com` | Üye | Limon, Fındık |
| `emre.yildiz@example.com` | Üye | Max |

## Ekran Görüntüleri

### Hayvan sahibi (Üye)

**Randevu alma:** klinik, hizmet ve hekim seçildikçe uygun saatler listelenir.

![Randevu alma](docs/Randevu_Alma.png)

**Evcil hayvanlarım:** sıradaki aşı tarihi kartın üzerinde görünür.

![Evcil hayvanlarım](docs/Evcil_Hayvanlarim.png)

**Hayvan detayı ve aşı karnesi**

![Hayvan detayı ve aşı geçmişi](docs/Hayvan_Detayi_Ve_Asi_Gecmisi.png)

**Randevularım**

![Randevularım](docs/Randevularım.png)

### Veteriner hekim

**Randevu paneli**

![Veteriner randevu paneli](docs/Veteriner_Randevu_Paneli.png)

**Muayene ekranı:** muayene notu ve klinik onaylı aşı kaydı.

![Muayene ekranı](docs/Muayene_Ekrani.png)

**Klinik ayarları** (yalnızca klinik sahibi)

![Klinik ayarları](docs/Klinik_Ayarlari.png)

### Admin

**Klinik yönetimi**

![Admin paneli klinikler](docs/Admin_Paneli_Klinikler.png)

**Veteriner hekim yönetimi**

![Admin paneli hekimler](docs/Admin_Paneli_Hekimler.png)

## REST API

Uçlar JSON döner. İş kuralı hataları `ProblemDetails` biçiminde döner. Giriş gerektiren uçlar sitedeki oturum çerezini kullanır.

| Metot | Uç | Açıklama | Yetki |
|---|---|---|---|
| GET | `/api/klinikler?arama=&hizmet=` | Klinikleri listeler | Herkes |
| GET | `/api/klinikler/{id}` | Klinik detayı | Herkes |
| GET | `/api/veterinerler?klinikId=&uzmanlik=&hizmetId=&gun=` | Hekimleri filtreler | Herkes |
| GET | `/api/randevular/uygun-saatler?veterinerHekimId=&hizmetId=&tarih=` | Hekimin uygun saatleri | Herkes |
| GET | `/api/randevular/benim?durum=` | Üyenin randevuları | Üye |
| POST | `/api/randevular` | Randevu oluşturur | Üye |
| GET | `/api/raporlar/klinik-ozet?klinikId=&baslangic=&bitis=` | Klinik özet raporu | Admin, Veteriner (kendi kliniği) |

**Durum kodları:** `200` başarılı, `201` oluşturuldu, `400` geçersiz istek, `401` giriş yok, `403` yetki yok, `404` bulunamadı, `409` saat çakışması.

### Örnek istek ve cevap

```http
POST /api/randevular
Content-Type: application/json

{
  "evcilHayvanId": 1,
  "klinikId": 1,
  "hizmetId": 1,
  "veterinerHekimId": 1,
  "tarih": "2026-12-14",
  "baslangicSaati": "11:00:00"
}
```

Cevap `201 Created`:

```json
{
  "mesaj": "Randevu talebiniz oluşturuldu. Veteriner hekim onayı bekleniyor."
}
```

Aynı istek tekrar gönderilirse cevap `409 Conflict`:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "Conflict",
  "status": 409,
  "detail": "Seçilen saat aralığı artık müsait değil. Lütfen başka bir saat seçin.",
  "traceId": "00-64bc82a4d0f4f2db25285cd7e7792890-dbdf1438e759f52d-00"
}
```

Tarayıcı konsolundan yapılan istekler:

![REST API isteği](docs/REST_API.png)

## MCP Sunucusu

Uygulama, yapay zekâ asistanlarının çağırabileceği bir MCP sunucusu içerir.

- **Adres:** `http://localhost:5273/mcp` (Streamable HTTP)
- **Yetkilendirme:** Her üye **MCP Anahtarım** sayfasından kişisel anahtar üretir ve `X-Mcp-Api-Key` başlığıyla gönderir. Araçlar yalnızca anahtar sahibinin verisini döndürür.

| Araç | Parametreler | Açıklama |
|---|---|---|
| `klinikleri_listele` | `arama` (isteğe bağlı) | Klinikler ve hizmetleri (ID, süre, ücret) |
| `uygun_saatler` | `hizmetId`, `tarih` | O gün boş hekimler ve saatleri |
| `asi_takvimi` | – | Üyenin hayvanları ve aşı kayıtları |
| `randevu_olustur` | `evcilHayvanId`, `klinikId`, `hizmetId`, `veterinerHekimId`, `tarih`, `baslangicSaati` | "Bekliyor" durumunda randevu oluşturur (veri yazar) |
| `randevularim` | – | Üyenin randevuları |

### MCP Inspector ile test

1. Uygulamayı `dotnet run --launch-profile http` ile başlatın.
2. Ayrı bir terminalde `npx @modelcontextprotocol/inspector` komutunu çalıştırın.
3. Transport olarak **Streamable HTTP**, URL olarak `http://localhost:5273/mcp` girin.
4. `X-Mcp-Api-Key` başlığına anahtarınızı ekleyip bağlanın.

**Araç listesi**

<img src="docs/MCP_Araclar.png" alt="MCP araç listesi" width="320">

**klinikleri_listele**

![klinikleri_listele sonucu](docs/MCP_klinikleri_listele.png)

**asi_takvimi**

![asi_takvimi sonucu](docs/MC_asi_takvimi.png)

**uygun_saatler:** istek ve sonuç

![uygun_saatler isteği](docs/MCP_uygun_saatler.png)

![uygun_saatler sonucu](docs/MCP_uygun_saatler_sonuc.png)

**randevu_olustur:** araç web ile aynı kuralları uygular. Geçmiş bir tarih gönderildiğinde randevu reddedilir.

![randevu_olustur isteği](docs/MCP_randevu_olustur.png)

![randevu_olustur sonucu](docs/MCP_randevu_olustur_sonuc.png)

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

Sunucuyu başlatıp Copilot sohbetinde (Agent modu) soru sorabilirsiniz. Aşağıdaki örnekte asistan aşı bilgisini okuyor ve ardından randevu oluşturuyor:

<img src="docs/MCP_VSCode.png" alt="VS Code üzerinden MCP kullanımı" width="600">
