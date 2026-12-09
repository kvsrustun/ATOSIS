using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("Makale")]
    public class Makale
    {
        [Key]
        public int Id { get; set; }

        public int FaaliyetlerId { get; set; }
        [ForeignKey("FaaliyetlerId")]
        public Faaliyet? Faaliyet { get; set; }

        public int? IndeksId { get; set; }
        [ForeignKey("IndeksId")]
        public Indeks? Indeks { get; set; }

        public int? QSinifiId { get; set; }
        [ForeignKey("QSinifiId")]
        public QSinifi? QSinifi { get; set; }

        public int? YazarSirasi { get; set; }
        public int? YazarSayisi { get; set; }
    }
}