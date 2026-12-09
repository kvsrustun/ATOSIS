using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("Fakulteler")]
    public class Fakultesi
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        [Column("Fakultesi")]
        public string FakultesiAdi { get; set; } = string.Empty;
    }
}
