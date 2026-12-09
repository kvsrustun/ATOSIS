using System.Collections.Generic;

namespace ATOSIS.Models.Dtos
{
    public class MakaleLookupDto
    {
        public List<IndeksLookupDto> Indeksler { get; set; } = new();
        public Dictionary<int, List<QSinifiLookupDto>> QSiniflari { get; set; } = new();
        public List<SimpleLookupDto> Nitelikler { get; set; } = new();
    }

    public class IndeksLookupDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public bool RequiresQClass { get; set; }
    }

    public class QSinifiLookupDto
    {
        public int Id { get; set; }
        public int IndeksId { get; set; }
        public string Ad { get; set; } = string.Empty;
    }

    public class SimpleLookupDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
    }
}

