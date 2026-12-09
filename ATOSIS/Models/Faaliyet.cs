using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("Faaliyetler")]
    public class Faaliyet
    {
        [Key]
        public int Id { get; set; }

        public int FaaliyetKategorileriId { get; set; }
        [ForeignKey("FaaliyetKategorileriId")]
        public FaaliyetKategori? FaaliyetKategori { get; set; }

        public int FaaliyetTurleriId { get; set; }
        [ForeignKey("FaaliyetTurleriId")]
        public FaaliyetTur? FaaliyetTur { get; set; }

        public int? YayinYil { get; set; }

        public int? NitelikId { get; set; }
        [ForeignKey("NitelikId")]
        public Nitelik? Nitelik { get; set; }

    }
}