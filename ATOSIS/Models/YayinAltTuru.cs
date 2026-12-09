namespace ATOSIS.Models
{
    public class YayinAltTuru
    {
        public int Id { get; set; }
        public int FaaliyetId { get; set; }      
        public string AltTur { get; set; }       
        public int? YayinYil { get; set; }

        // Yayın ile ilgili seçimler (opsiyonel/nullable)
        public int? IndeksId { get; set; }       
        public int? QSinifiId { get; set; }      
        public int? NitelikId { get; set; }      

        // Yazar bilgileri (hesaplama için)
        public int? YazarSayisi { get; set; }
        public int? YazarSirasi { get; set; }
        public bool IsSenior { get; set; } = false;

        // Navigasyon
        public Faaliyet Faaliyet { get; set; }
        public Indeks Indeks { get; set; }
        public QSinifi QSinifi { get; set; }
        public Nitelik Nitelik { get; set; }
    }
}
