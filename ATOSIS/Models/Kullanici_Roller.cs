namespace ATOSIS.Models
{
    public class Kullanici_Roller
    {
        public int Id { get; set; }
        public int KullaniciId { get; set; }
        public int RolId { get; set; }

        public Kullanici Kullanici { get; set; }
        public Rol Rol { get; set; }
    }
}