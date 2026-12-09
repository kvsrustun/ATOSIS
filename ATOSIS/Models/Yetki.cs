using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("Yetkiler")]
    public class Yetki
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string YetkiAdi { get; set; } = string.Empty;
    }
}