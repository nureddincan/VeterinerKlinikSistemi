using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikSistemi.Models.Entities
{
    public class HekimMusaitlik
    {
        public int Id { get; set; } // HekimMusaitlik tablosunun birincil anahtarını temsil eden Id özelliği

        [Required]
        public DayOfWeek Gun { get; set; } // Haftanın günü (Pazartesi - Pazar)

        public TimeOnly BaslangicSaati { get; set; }
        public TimeOnly BitisSaati { get; set; }

        public int VeterinerHekimId { get; set; }
        public VeterinerHekim? VeterinerHekim { get; set; }
    }
}