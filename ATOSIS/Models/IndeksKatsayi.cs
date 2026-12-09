namespace ATOSIS.Models
{
    public class IndeksKatsayi
    {
        public int Id { get; set; }
        public int IndeksId { get; set; }   
        public decimal Katsayi { get; set; }

        public Indeks Indeks { get; set; }
    }
}
