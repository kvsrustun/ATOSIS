namespace ATOSIS.Models.Dtos
{
    public class YoksisFaaliyetDto
    {
        public string Tur { get; set; } = "";
        public string Ad { get; set; } = "";
        public string Tarih { get; set; } = "";
        public decimal Puan { get; set; }
        public string Detay { get; set; } = "";
        public string KategoriKodu { get; set; } = ""; // Örn: "PROJE", "YAYIN", "BILDIRI", "ATIF"
        public string MaddeKodu { get; set; } = "";    // Örn: "YAYIN_1", "PROJE_1", "ATIF_1"
        public int KisiSayisi { get; set; } = 1;       // Fotoğraftaki "Sayı" (toplam yazar sayısı)
        public int YazarSirasi { get; set; } = 1;      // Fotoğraftaki "Sıra" (kaçıncı yazar olduğu)
    }
}