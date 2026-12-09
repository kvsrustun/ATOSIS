using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("Basvuru_Hareketleri")]
    public class BasvuruHareket
    {
        public int Id { get; set; }

        public int BasvuruId { get; set; }
        [ForeignKey("BasvuruId")]
        public Basvuru? Basvuru { get; set; }

        public int IslemYapanKullaniciId { get; set; }
        [ForeignKey("IslemYapanKullaniciId")]
        public Kullanici? IslemYapanKullanici { get; set; }

        public int? EskiDurumId { get; set; }
        [ForeignKey("EskiDurumId")]
        public BasvuruDurumTanim? EskiDurum { get; set; }

        public int YeniDurumId { get; set; }
        [ForeignKey("YeniDurumId")]
        public BasvuruDurumTanim? YeniDurum { get; set; }

        public string? Aciklama { get; set; }

        public DateTime? IslemTarihi { get; set; }
    }
}