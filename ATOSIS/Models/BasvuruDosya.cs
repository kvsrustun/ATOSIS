using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("Basvuru_Dosyalari")]
    public class BasvuruDosya
    {
        [Key]
        public int Id { get; set; }

        public int BasvurularId { get; set; }
        [ForeignKey("BasvurularId")]
        public Basvuru? Basvuru { get; set; }

        [Required]
        [MaxLength(500)]
        public string DosyaYolu { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? DosyaAdi { get; set; }

        [MaxLength(50)]
        public string? DosyaTuru { get; set; }

        public DateTime? YuklemeTarihi { get; set; }

        public string? RevizeNotu { get; set; }

        public int? BasvuruFaaliyetId { get; set; }
    }

}
