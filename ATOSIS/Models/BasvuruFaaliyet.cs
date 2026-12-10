public class BasvuruFaaliyet
{
    public int Id { get; set; }
    public int BasvurularId { get; set; }

    public string MaddeKodu { get; set; } = "";   // Örn: "YAYIN_1", "YAYIN_5", "PROJE_1"
    public string FaaliyetAdi { get; set; } = "";
    public int Yil { get; set; }
    public int KisiSayisi { get; set; } = 1;      // Fotoğraftaki "Sayı" (2)
    public int YazarSirasi { get; set; } = 1;     // Fotoğraftaki "Sıra" (1)

    public decimal BeyanPuan { get; set; }        // Hesaplanan puan (19.2)
    public decimal? OnayPuan { get; set; }        // Komisyonun onayladığı puan

    public string Durum { get; set; } = "Beklemede"; // Beklemede | Onaylandı | Revize
    public string? RevizeNotu { get; set; }
    public string? RevizeCevabi { get; set; }

    public int? KanitDosyaId { get; set; }        // O faaliyete özel yüklenen / üretilen PDF
    public bool YoksisKaynakli { get; set; }
}