using ATOSIS.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Komisyon_Uyeleri")]
public class KomisyonUye
{
    [Key]
    public int Id { get; set; }

    public int KomisyonId { get; set; }
    [ForeignKey("KomisyonId")]
    public Komisyon? Komisyon { get; set; }

    public int KullaniciId { get; set; }
    [ForeignKey("KullaniciId")]
    public Kullanici? Kullanici { get; set; }

    public int UyelikTuruId { get; set; }
    [ForeignKey("UyelikTuruId")]
    public KomisyonUyelikTur? UyelikTuru { get; set; }

    // --- BU SATIRI EKLE ---
    public bool AktifMi { get; set; } = true;
}