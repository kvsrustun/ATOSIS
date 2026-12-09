using System.ComponentModel.DataAnnotations.Schema;

namespace ATOSIS.Models
{
    [Table("Rol_Yetkileri")]
    public class RolYetki
    {
        public int Id { get; set; }

        public int RolId { get; set; }
        [ForeignKey("RolId")]
        public Rol? Rol { get; set; }

        public int YetkiId { get; set; }
        [ForeignKey("YetkiId")]
        public Yetki? Yetki { get; set; }
    }
}