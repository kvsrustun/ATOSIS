using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("Basvuru_Durum_Tanimlari")]
    public class BasvuruDurumTanim
    {
        [Key]
        public int Id { get; set; }

        public int DurumKodId { get; set; }
        [ForeignKey("DurumKodId")]
        public DurumKod? DurumKod { get; set; }

        [MaxLength(255)]
        public string? DurumAciklamasi { get; set; }
    }
}