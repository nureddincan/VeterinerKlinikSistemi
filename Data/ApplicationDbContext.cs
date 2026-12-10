using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Models.Entities;

namespace VeterinerKlinikSistemi.Data
{
    // IdentityDbContext'ten türediği için kullanıcı ve rol tabloları hazır gelir
    public class ApplicationDbContext : IdentityDbContext<AppUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Her DbSet veritabanında bir tabloya karşılık gelir
        public DbSet<Klinik> Klinikler { get; set; }
        public DbSet<Hizmet> Hizmetler { get; set; }
        public DbSet<VeterinerHekim> VeterinerHekimler { get; set; }
        public DbSet<HekimMusaitlik> HekimMusaitlikleri { get; set; }
        public DbSet<EvcilHayvan> EvcilHayvanlar { get; set; }
        public DbSet<AsiKaydi> AsiKayitlari { get; set; }
        public DbSet<Randevu> Randevular { get; set; }
        public DbSet<KlinikDavet> KlinikDavetler { get; set; }

        // Tablolar arası ilişkiler ve silme kuralları (Fluent API)
        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Identity tablolarının ayarları için gerekli
            base.OnModelCreating(builder);

            // Bir hesabın tek hekim profili olur. Profil varken hesap silinemez
            builder.Entity<VeterinerHekim>()
                .HasOne(v => v.AppUser)
                .WithOne(u => u.VeterinerProfili)
                .HasForeignKey<VeterinerHekim>(v => v.AppUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Sahip hesabı silinirse klinik kalır, SahipUserId boşalır
            builder.Entity<Klinik>()
                .HasOne(k => k.Sahip)
                .WithMany()
                .HasForeignKey(k => k.SahipUserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Hekim - Hizmet çoka çok, ara tablo: VeterinerHizmetler
            builder.Entity<VeterinerHekim>()
                .HasMany(v => v.VerebildigiHizmetler)
                .WithMany(h => h.VeterinerHekimler)
                .UsingEntity(j => j.ToTable("VeterinerHizmetler"));

            // Davet bağlantısındaki token tekrar edemez
            builder.Entity<KlinikDavet>()
                .HasIndex(d => d.Token)
                .IsUnique();

            // Klinik silinince davetleri de silinir
            builder.Entity<KlinikDavet>()
                .HasOne(d => d.Klinik)
                .WithMany()
                .HasForeignKey(d => d.KlinikId)
                .OnDelete(DeleteBehavior.Cascade);

            // Randevusu olan hekim ve hizmet silinemez, geçmiş kaybolmasın
            builder.Entity<Randevu>()
                .HasOne(r => r.VeterinerHekim)
                .WithMany(v => v.Randevular)
                .HasForeignKey(r => r.VeterinerHekimId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Randevu>()
                .HasOne(r => r.Hizmet)
                .WithMany()
                .HasForeignKey(r => r.HizmetId)
                .OnDelete(DeleteBehavior.Restrict);

            // Hayvan silinirse randevuları da silinir
            builder.Entity<Randevu>()
                .HasOne(r => r.EvcilHayvan)
                .WithMany(e => e.Randevular)
                .HasForeignKey(r => r.EvcilHayvanId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}