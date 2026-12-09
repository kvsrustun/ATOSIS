using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("Akademik_Donemler")]
    public class AkademikDonem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string DonemAdi { get; set; } = string.Empty;

        public DateTime BaslangicTarihi { get; set; }
        public DateTime BitisTarihi { get; set; }

        [Column("AktifMi")]
        public bool AktifMi { get; set; } = true;
    }
}