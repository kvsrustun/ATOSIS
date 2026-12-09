using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("Komisyon_Degerlendirmeleri")]
    public class KomisyonDegerlendirme
    {
        [Key]
        public int Id { get; set; }

        public int BasvuruId { get; set; }
        [ForeignKey("BasvuruId")]
        public Basvuru? Basvuru { get; set; }

        public int KomisyonUyeId { get; set; }
        [ForeignKey("KomisyonUyeId")]
        public KomisyonUye? KomisyonUye { get; set; }

        public int KararId { get; set; }

        public string? Aciklama { get; set; }

        public DateTime DegerlendirmeTarihi { get; set; } = DateTime.Now;
    }
}

