using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("Dergi_Editorlugu")]
    public class DergiEditorlugu
    {
        [Key]
        public int Id { get; set; }

        public int FaaliyetlerId { get; set; }
        [ForeignKey("FaaliyetlerId")]
        public Faaliyet? Faaliyet { get; set; }

        [MaxLength(150)]
        public string? Rol { get; set; }

        public int? IndekslerId { get; set; }
        [ForeignKey("IndekslerId")]
        public Indeks? Indeks { get; set; }
    }
}