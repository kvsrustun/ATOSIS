using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("Kitap_Kitap_Bolumu")]
    public class Kitap
    {
        [Key]
        public int Id { get; set; }

        public int FaaliyetlerId { get; set; }
        [ForeignKey("FaaliyetlerId")]
        public Faaliyet? Faaliyet { get; set; }

        [MaxLength(150)]
        public string? YayineviTuru { get; set; }

        [MaxLength(150)]
        public string? KitapRol { get; set; }

        [MaxLength(50)]
        public string? ISBN { get; set; }
    }
}