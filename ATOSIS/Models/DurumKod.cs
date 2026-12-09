using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("Durum_Kodlari")]
    public class DurumKod
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Kod { get; set; } = string.Empty;
    }
}