using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("BasvuruRevizeMesajlari")]
    public class BasvuruRevizeMesaj
    {
        [Key]
        public int Id { get; set; }

        public int BasvuruId { get; set; }
        [ForeignKey("BasvuruId")]
        public Basvuru? Basvuru { get; set; }

        public int? BasvuruFaaliyetId { get; set; }
        [ForeignKey("BasvuruFaaliyetId")]
        public BasvuruFaaliyet? BasvuruFaaliyet { get; set; }

        public int GonderenKullaniciId { get; set; }
        public int AliciKullaniciId { get; set; }

        [Required]
        [MaxLength(20)]
        public string GonderenRol { get; set; } = "KOMISYON"; // KOMISYON | BASVURAN

        [Required]
        [MaxLength(1500)]
        public string Mesaj { get; set; } = string.Empty;

        public bool TaslakMi { get; set; } = false;

        public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;
    }
}