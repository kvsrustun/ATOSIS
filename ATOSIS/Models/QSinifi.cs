using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    public class QSinifi
    {
        public int Id { get; set; }
        public int IndeksId { get; set; }     

        [Column("QSinifi")]
        public string QSinifiAdi { get; set; } 

        public decimal Katsayi { get; set; }   

        public Indeks Indeks { get; set; }
    }
}
