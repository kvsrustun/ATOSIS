using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("BasvuruFaaliyetDegerlendirmeleri")]
    public class BasvuruFaaliyetDegerlendirme
    {
        [Key]
        public int Id { get; set; }
        public int BasvurularId { get; set; }
        public int BasvuruFaaliyetId { get; set; }
        public int KullaniciId { get; set; }
        public int RolId { get; set; } // 3 = Birim Komisyonu, 4 = ATDDİK

        [Required]
        [MaxLength(30)]
        public string Durum { get; set; } = "Beklemede"; // Beklemede | Onaylandı | Revize | Reddedildi

        [Column(TypeName = "DECIMAL(6,2)")]
        public decimal? OnayPuan { get; set; }

        [MaxLength(1000)]
        public string? RevizeNotu { get; set; }
        [MaxLength(2000)]
        public string? RevizeCevabi { get; set; }

        public DateTime Tarih { get; set; } = DateTime.Now;
    }
}