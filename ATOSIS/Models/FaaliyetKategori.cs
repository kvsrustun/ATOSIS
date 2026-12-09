using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("Faaliyet_Kategorileri")]
    public class FaaliyetKategori
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string KategoriAdi { get; set; } = string.Empty;

        [Column(TypeName = "DECIMAL(6,2)")]
        public decimal MaksimumPuan { get; set; }
    }
}