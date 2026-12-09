using System.ComponentModel.DataAnnotations;

namespace ATOSIS.Models.Dtos
{
    public class MakaleCalculationRequest
    {
        public int? FaaliyetId { get; set; }

        [Required]
        public string FaaliyetTuru { get; set; } = "yayin";

        [Range(1, int.MaxValue)]
        public int IndeksId { get; set; }

        public int? QSinifiId { get; set; }

        [Range(1, int.MaxValue)]
        public int Id { get; set; }

        [Range(1990, int.MaxValue)]
        public int YayinYili { get; set; }

        [Range(1, int.MaxValue)]
        public int YazarSayisi { get; set; }

        [Range(1, int.MaxValue)]
        public int YazarSirasi { get; set; }

        [Range(1, int.MaxValue)]
        public int UnvanId { get; set; }
    }
}

