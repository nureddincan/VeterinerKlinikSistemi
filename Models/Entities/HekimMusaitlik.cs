using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikSistemi.Models.Entities
{
    // Hekimin haftanın bir günündeki çalışma aralığı
    public class HekimMusaitlik
    {
        public int Id { get; set; }

        [Required]
        public DayOfWeek Gun { get; set; }

        public TimeOnly BaslangicSaati { get; set; }
        public TimeOnly BitisSaati { get; set; }

        public int VeterinerHekimId { get; set; }
        public VeterinerHekim? VeterinerHekim { get; set; }
    }
}