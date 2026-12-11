using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("BasvuruFaaliyetleri")]
    public class BasvuruFaaliyet
    {
        [Key]
        public int Id { get; set; }

        public int BasvurularId { get; set; }

        [ForeignKey("BasvurularId")]
        public Basvuru? Basvuru { get; set; }

        [Required]
        [MaxLength(40)]
        public string KategoriKodu { get; set; } = ""; // Örn: "PROJE", "YAYIN", "BILDIRI", "ATIF"

        [Required]
        [MaxLength(40)]
        public string MaddeKodu { get; set; } = ""; // Örn: "YAYIN_1", "YAYIN_5"

        [Required]
        [MaxLength(500)]
        public string FaaliyetAdi { get; set; } = "";

        [MaxLength(1500)]
        public string? Detay { get; set; }

        public int Yil { get; set; }
        public int KisiSayisi { get; set; } = 1;   // Sayı
        public int YazarSirasi { get; set; } = 1;  // Sıra

        [Column(TypeName = "DECIMAL(6,2)")]
        public decimal BeyanPuan { get; set; }

        [Column(TypeName = "DECIMAL(6,2)")]
        public decimal? OnayPuan { get; set; }

        [Required]
        [MaxLength(30)]
        public string Durum { get; set; } = "Beklemede"; // Beklemede | Onaylandı | Revize | Reddedildi

        [MaxLength(1000)]
        public string? RevizeNotu { get; set; }

        [MaxLength(1000)]
        public string? RevizeCevabi { get; set; }

        public bool YoksisKaynakli { get; set; }

        public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;
    }
}