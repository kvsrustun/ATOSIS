using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("Faaliyet_Turleri")]
    public class FaaliyetTur
    {
        [Key]
        public int Id { get; set; }

        public int KategoriId { get; set; }
        [ForeignKey("KategoriId")]
        public FaaliyetKategori? FaaliyetKategori { get; set; }

        [Required]
        [MaxLength(200)]
        public string TurAdi { get; set; } = string.Empty;
    }
}