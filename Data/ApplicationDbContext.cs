using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Models.Entities;

namespace VeterinerKlinikSistemi.Data
{
    public class ApplicationDbContext : IdentityDbContext<AppUser> // IdentityDbContext<AppUser> sınıfını kullanarak AppUser ile ilişkili kimlik tablolarını yönetir. Şunu sağlar: kullanıcı yönetimi, kimlik doğrulama ve yetkilendirme işlemleri için gerekli tabloları içerir.
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) // DbContextOptions<ApplicationDbContext> parametresi ile yapılandırma seçeneklerini alır ve base sınıfına iletir. Şunu sağlar: veritabanı bağlantısı ve diğer yapılandırma ayarlarını yönetir.
        {
        }

        public DbSet<Klinik> Klinikler { get; set; } // DbSet<Klinik> özelliği, Klinik varlıklarını temsil eden bir koleksiyonu sağlar. Şunu sağlar: Klinik tablosuna erişim ve CRUD işlemleri için kullanılabilir.
        public DbSet<Hizmet> Hizmetler { get; set; } // DbSet<Hizmet> özelliği, Hizmet varlıklarını temsil eden bir koleksiyonu sağlar. Şunu sağlar: Hizmet tablosuna erişim ve CRUD işlemleri için kullanılabilir.
        public DbSet<VeterinerHekim> VeterinerHekimler { get; set; } // DbSet<VeterinerHekim> özelliği, VeterinerHekim varlıklarını temsil eden bir koleksiyonu sağlar. Şunu sağlar: VeterinerHekim tablosuna erişim ve CRUD işlemleri için kullanılabilir.
        public DbSet<HekimMusaitlik> HekimMusaitlikleri { get; set; } // DbSet<HekimMusaitlik> özelliği, HekimMusaitlik varlıklarını temsil eden bir koleksiyonu sağlar. Şunu sağlar: HekimMusaitlik tablosuna erişim ve CRUD işlemleri için kullanılabilir.
        public DbSet<EvcilHayvan> EvcilHayvanlar { get; set; } // DbSet<EvcilHayvan> özelliği, EvcilHayvan varlıklarını temsil eden bir koleksiyonu sağlar. Şunu sağlar: EvcilHayvan tablosuna erişim ve CRUD işlemleri için kullanılabilir.
        public DbSet<AsiKaydi> AsiKayitlari { get; set; } // DbSet<AsiKaydi> özelliği, AsiKaydi varlıklarını temsil eden bir koleksiyonu sağlar. Şunu sağlar: AsiKaydi tablosuna erişim ve CRUD işlemleri için kullanılabilir.
        public DbSet<Randevu> Randevular { get; set; } // DbSet<Randevu> özelliği, Randevu varlıklarını temsil eden bir koleksiyonu sağlar. Şunu sağlar: Randevu tablosuna erişim ve CRUD işlemleri için kullanılabilir.
        public DbSet<KlinikDavet> KlinikDavetler { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        { // OnModelCreating metodu, veritabanı modelini yapılandırmak için kullanılır. Şunu sağlar: ilişkileri, kısıtlamaları ve diğer yapılandırma ayarlarını tanımlamak için kullanılır.
            base.OnModelCreating(builder); // base.OnModelCreating(builder) çağrısı, IdentityDbContext sınıfının OnModelCreating metodunu çağırır. Şunu sağlar: Identity tablolarının doğru şekilde yapılandırılmasını ve ilişkilerin oluşturulmasını sağlar.

            // VeterinerHekim - AppUser bire-bir ilişkisi
            builder.Entity<VeterinerHekim>() // VeterinerHekim varlığı için yapılandırma başlatılır.
                .HasOne(v => v.AppUser) // VeterinerHekim'in, kendisine ait tek bir AppUser hesabına sahip olduğunu belirtir.
                .WithOne(u => u.VeterinerProfili) // Her AppUser'ın yalnızca bir VeterinerProfili olabileceğini tanımlar.
                .HasForeignKey<VeterinerHekim>(v => v.AppUserId) // VeterinerHekim tablosunda AppUserId sütununun yabancı anahtar olduğunu belirtir. VeterinerHekim ile AppUser arasındaki ilişkiyi tanımlar.
                .OnDelete(DeleteBehavior.Restrict); // Silme davranışını "Restrict" olarak ayarlar, yani bir AppUser silinmeye çalışıldığında, eğer bir VeterinerHekim kaydı varsa silme işlemi engellenir. Bu, kaskad silme döngülerini önler.

            builder.Entity<Klinik>() // Klinik varlığı için yapılandırma başlatılır.
                .HasOne(k => k.Sahip) // Klinik'in, kendisine ait tek bir Sahip (AppUser) olduğunu belirtir.
                .WithMany() // Her AppUser'ın birden fazla Klinik sahibi olabileceğini belirtir. Bu, Klinik ile AppUser arasındaki ilişkiyi tanımlar.
                .HasForeignKey(k => k.SahipUserId) // Klinik tablosunda SahipUserId sütununun yabancı anahtar olduğunu belirtir. Bu, Klinik ile AppUser arasındaki ilişkiyi tanımlar.
                .OnDelete(DeleteBehavior.SetNull); // Silme davranışını "SetNull" olarak ayarlar, yani bir AppUser silindiğinde, ona ait Klinik kayıtlarının SahipUserId sütunu null olarak güncellenir. Bu, kaskad silme döngülerini önler ve ilişkili verilerin tutarlılığını sağlar.

            // VeterinerHekim - Hizmet çoka-çok ara tablo adı
            builder.Entity<VeterinerHekim>()
                .HasMany(v => v.VerebildigiHizmetler) // VeterinerHekim'in birden fazla hizmet verebileceğini belirtir.
                .WithMany(h => h.VeterinerHekimler) // Hizmet'in birden fazla VeterinerHekim tarafından verilebileceğini belirtir. Bu, çoka-çok ilişkiyi tanımlar.
                .UsingEntity(j => j.ToTable("VeterinerHizmetler")); // Ara tabloyu "VeterinerHizmetler" olarak adlandırır. Bu tablo, VeterinerHekim ve Hizmet arasındaki çoka-çok ilişkiyi temsil eder.

            builder.Entity<KlinikDavet>()
                .HasIndex(d => d.Token)
                .IsUnique();

            builder.Entity<KlinikDavet>()
                .HasOne(d => d.Klinik)
                .WithMany()
                .HasForeignKey(d => d.KlinikId)
                .OnDelete(DeleteBehavior.Cascade);

            // Randevu silme davranışları (kaskad döngülerini önlemek için Restrict)
            builder.Entity<Randevu>()
                .HasOne(r => r.VeterinerHekim) // Randevu'nun bir VeterinerHekim ile ilişkili olduğunu belirtir.
                .WithMany(v => v.Randevular) // VeterinerHekim'in birden fazla Randevu'ya sahip olabileceğini belirtir.
                .HasForeignKey(r => r.VeterinerHekimId) // Randevu tablosunda VeterinerHekimId sütununun yabancı anahtar olduğunu belirtir. Bu, Randevu ile VeterinerHekim arasındaki ilişkiyi tanımlar.
                .OnDelete(DeleteBehavior.Restrict); // Silme davranışını "Restrict" olarak ayarlar, yani bir VeterinerHekim silinmeye çalışıldığında, eğer bir Randevu kaydı varsa silme işlemi engellenir. Bu, kaskad silme döngülerini önler.

            builder.Entity<Randevu>()
                .HasOne(r => r.Hizmet) // Randevu'nun bir Hizmet ile ilişkili olduğunu belirtir.
                .WithMany() // Hizmet'in birden fazla Randevu'ya sahip olabileceğini belirtir. Bu, Hizmet ile Randevu arasındaki ilişkiyi tanımlar.
                .HasForeignKey(r => r.HizmetId) // Randevu tablosunda HizmetId sütununun yabancı anahtar olduğunu belirtir. Bu, Randevu ile Hizmet arasındaki ilişkiyi tanımlar.
                .OnDelete(DeleteBehavior.Restrict); // Silme davranışını "Restrict" olarak ayarlar, yani bir Hizmet silinmeye çalışıldığında, eğer bir Randevu kaydı varsa silme işlemi engellenir. Bu, kaskad silme döngülerini önler. 

            builder.Entity<Randevu>()
                .HasOne(r => r.EvcilHayvan) // Randevu'nun bir EvcilHayvan ile ilişkili olduğunu belirtir.
                .WithMany(e => e.Randevular) // EvcilHayvan'ın birden fazla Randevu'ya sahip olabileceğini belirtir. Bu, EvcilHayvan ile Randevu arasındaki ilişkiyi tanımlar.
                .HasForeignKey(r => r.EvcilHayvanId) // Randevu tablosunda EvcilHayvanId sütununun yabancı anahtar olduğunu belirtir. Bu, Randevu ile EvcilHayvan arasındaki ilişkiyi tanımlar.
                .OnDelete(DeleteBehavior.Cascade); // Silme davranışını "Cascade" olarak ayarlar, yani bir EvcilHayvan silindiğinde, ona ait tüm Randevu kayıtları da otomatik olarak silinir. Bu, ilişkili verilerin tutarlılığını sağlar.
        }
    }
}