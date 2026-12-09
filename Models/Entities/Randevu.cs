using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerKlinikSistemi.Models.Entities
{
    public enum RandevuDurumu // Randevu durumlarını temsil eden enum. Bu enum, randevuların farklı durumlarını belirtmek için kullanılır. Örneğin, bir randevu beklemede, onaylanmış, reddedilmiş, tamamlanmış veya iptal edilmiş olabilir. Bu enum, randevu yönetimi ve durum takibi için önemlidir.
    {
        Bekliyor = 0,
        Onaylandi = 1,
        Reddedildi = 2,
        Tamamlandi = 3,
        IptalEdildi = 4
    }

    public class Randevu // Randevu bilgilerini temsil eden entity. Bu sınıf, randevuların veritabanında nasıl saklanacağını ve ilişkili olduğu diğer entitylerle olan ilişkilerini belirtir. Randevu, bir evcil hayvanın belirli bir klinikte belirli bir hizmet için belirli bir veteriner hekimle yaptığı randevuyu temsil eder.
    {
        internal const string CakismaKisitiAdi = "EX_Randevular_Hekim_AktifSaatAraligi";

        public int Id { get; set; }

        // PostgreSQL timestamptz uyumluluğu için UTC olarak saklanır
        public DateTime RandevuBaslangic { get; set; }
        public DateTime RandevuBitis { get; set; }

        public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;

        // Randevu oluşturulduğu andaki hizmet ücreti ve süresi sabitlenir
        [Column(TypeName = "decimal(18,2)")]
        public decimal Ucret { get; set; }
        public int SureDakika { get; set; }

        // Tamamlanan randevular için veteriner hekimin gireceği muayene notu
        [StringLength(1000)]
        public string? MuayeneNotu { get; set; }

        public int EvcilHayvanId { get; set; }
        public EvcilHayvan? EvcilHayvan { get; set; }

        public int HizmetId { get; set; }
        public Hizmet? Hizmet { get; set; }

        public int VeterinerHekimId { get; set; }
        public VeterinerHekim? VeterinerHekim { get; set; }
    }
}
