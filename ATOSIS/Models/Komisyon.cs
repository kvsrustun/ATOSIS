using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("Komisyonlar")]
    public class Komisyon
    {
        [Key]
        public int Id { get; set; }

        public int KomisyonTurId { get; set; }
        [ForeignKey("KomisyonTurId")]
        public KomisyonTur? KomisyonTur { get; set; }

        public int? FakulteId { get; set; }
        [ForeignKey("FakulteId")]
        public Fakultesi? Fakultesi { get; set; }

        public int? BolumId { get; set; }
        [ForeignKey("BolumId")]
        public Bolum? Bolum { get; set; }

        public bool AktifMi { get; set; } = true;
    }
}