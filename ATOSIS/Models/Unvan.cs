using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("Unvanlar")]
    public class Unvan
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("UnvanAdi")]
        public string UnvanAdi { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "DECIMAL(3,2)")]
        public decimal Katsayi { get; set; }
    }
}
