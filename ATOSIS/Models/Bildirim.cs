using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("Bildirimler")]
    public class Bildirim
    {
        [Key]
        public int Id { get; set; }

        public int KullaniciId { get; set; }
        [ForeignKey("KullaniciId")]
        public Kullanici? Kullanici { get; set; }

        public int? BasvuruId { get; set; }
        [ForeignKey("BasvuruId")]
        public Basvuru? Basvuru { get; set; }

        [MaxLength(50)]
        public string Tip { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Baslik { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string Mesaj { get; set; } = string.Empty;

        [MaxLength(50)]
        public string HedefView { get; set; } = "dashboard";
        public int? HedefRolId { get; set; }
        public bool OkunduMu { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    }
}
