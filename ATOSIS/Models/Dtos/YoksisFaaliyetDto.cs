namespace ATOSIS.Models.Dtos
{
    public class YoksisFaaliyetDto
    {
        public string Tur { get; set; } = "";
        public string Ad { get; set; } = "";
        public string Tarih { get; set; } = "";
        public decimal Puan { get; set; }
        public string Detay { get; set; } = "";
    }
}