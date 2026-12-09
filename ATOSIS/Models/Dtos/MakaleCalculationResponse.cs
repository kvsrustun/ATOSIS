using System.Collections.Generic;

namespace ATOSIS.Models.Dtos
{
    public class MakaleCalculationResponse
    {
        public bool Success { get; set; }
        public decimal? Puan { get; set; }
        public decimal? TemelPuan { get; set; }
        public decimal? KategoriKatsayi { get; set; }
        public decimal? KatkiOrani { get; set; }
        public bool? Basvurabilir { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<string> Errors { get; set; } = new();
    }
}

