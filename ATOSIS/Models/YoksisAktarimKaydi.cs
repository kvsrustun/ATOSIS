using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("YoksisAktarimKayitlari")]
    public class YoksisAktarimKaydi
    {
        public int Id { get; set; }

        public int KullaniciId { get; set; }

        [ForeignKey(nameof(KullaniciId))]
        public Kullanici? Kullanici { get; set; }

        [Required]
        [MaxLength(300)]
        public string AramaMetni { get; set; } = "";

        [MaxLength(300)]
        public string? ArastirmaciAdi { get; set; }

        [Required]
        public string FaaliyetlerJson { get; set; } = "";

        public DateTime OlusturulmaTarihi { get; set; }

        public DateTime GuncellenmeTarihi { get; set; }
    }
}
