using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("Bolumler")]
    public class Bolum
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        [Column("Bolum")]
        public string BolumAdi { get; set; } = string.Empty;

        public int? FakultesiId { get; set; }
        
        [ForeignKey("FakultesiId")]
        public Fakultesi? Fakultesi { get; set; }
    }
}
