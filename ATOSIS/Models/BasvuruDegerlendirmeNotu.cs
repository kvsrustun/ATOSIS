using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("Basvuru_Degerlendirme_Notlari")]
    public class BasvuruDegerlendirmeNotu
    {
        [Key]
        public int Id { get; set; }

        public int BasvuruId { get; set; }
        // public Basvuru? Basvuru { get; set; }

        public string? Aciklama { get; set; }

        public DateTime IslemTarihi { get; set; }

        public int DurumId { get; set; }
    }
}