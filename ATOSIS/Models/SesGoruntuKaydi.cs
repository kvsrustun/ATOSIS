using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("Ses_Goruntu_Kaydi")]
    public class SesGoruntuKaydi
    {
        [Key]
        public int Id { get; set; }

        public int FaaliyetlerId { get; set; }
        [ForeignKey("FaaliyetlerId")]
        public Faaliyet? Faaliyet { get; set; }

        [MaxLength(150)]
        public string? Tur { get; set; }
    }
}