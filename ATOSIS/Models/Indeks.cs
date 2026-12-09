using System.Collections.Generic;

namespace ATOSIS.Models
{
    public class Indeks
    {
        public int Id { get; set; }
        public string IndeksAdi { get; set; }  

        public List<QSinifi> QSiniflari { get; set; } = new();
        public List<IndeksKatsayi> IndeksKatsayilari { get; set; } = new();
    }
}
