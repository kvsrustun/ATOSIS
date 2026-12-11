using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("Basvurular")]
    public class Basvuru
    {
        public int Id { get; set; }

        public string? BasvuruKod { get; set; }

        public int KullaniciId { get; set; }
        [ForeignKey("KullaniciId")]
        public Kullanici? Kullanici { get; set; }

        public int DonemId { get; set; }
        [ForeignKey("DonemId")]
        public AkademikDonem? AkademikDonem { get; set; }

        public int DurumId { get; set; }
        [ForeignKey("DurumId")]
        public BasvuruDurumTanim? Durum { get; set; }

        [Column(TypeName = "DECIMAL(6,2)")]
        public decimal? BeyanEdilenPuan { get; set; }

        [Column(TypeName = "DECIMAL(6,2)")]
        public decimal? OnaylananPuan { get; set; }

        public DateTime? OlusturulmaTarihi { get; set; }
        public DateTime? GuncellemeTarihi { get; set; }

        public int? KomisyonKararId { get; set; }  
        public DateTime? SonKararTarihi { get; set; }
        public string? SonKararAciklama { get; set; }

        public bool BeyanOnay { get; set; }
        public int BirimRevizeSayisi { get; set; } = 0;
        public int AtddikRevizeSayisi { get; set; } = 0;
    }
}