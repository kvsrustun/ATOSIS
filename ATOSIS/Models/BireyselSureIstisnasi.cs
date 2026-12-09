using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    public class BireyselSureIstisnasi
    {
        [Key]
        public int Id { get; set; }

        public int KullaniciId { get; set; }

        [ForeignKey("KullaniciId")]
        public Kullanici Kullanici { get; set; } = null!;

        /// <summary>"BASVURU", "DOSYA_YUKLEME" veya "ITIRAZ"</summary>
        [Required]
        [MaxLength(30)]
        public string IslemTuru { get; set; } = "BASVURU";

        public DateTime BaslangicTarihi { get; set; }
        public DateTime BitisTarihi { get; set; }

        [Required]
        [MaxLength(500)]
        public string Aciklama { get; set; } = string.Empty;

        public int TanimlayanKullaniciId { get; set; }

        [MaxLength(50)]
        public string TanimlayanRolAdi { get; set; } = string.Empty;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public bool AktifMi { get; set; } = true;
    }
}