using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("Komisyon_Uyelik_Turleri")]
    public class KomisyonUyelikTur
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string TurAdi { get; set; } = string.Empty;
    }
}