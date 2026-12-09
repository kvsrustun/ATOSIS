using Microsoft.EntityFrameworkCore;

namespace ATOSIS.Data
{
    public static class DbMigration202607BireyselIstisna
    {
        public static void Apply(AppDbContext db)
        {
            db.Database.ExecuteSqlRaw("""
                CREATE TABLE IF NOT EXISTS `BireyselSureIstisnalari` (
                  `Id` int NOT NULL AUTO_INCREMENT,
                  `KullaniciId` int NOT NULL,
                  `IslemTuru` varchar(30) CHARACTER SET utf8mb4 NOT NULL,
                  `BaslangicTarihi` datetime(6) NOT NULL,
                  `BitisTarihi` datetime(6) NOT NULL,
                  `Aciklama` varchar(500) CHARACTER SET utf8mb4 NOT NULL,
                  `TanimlayanKullaniciId` int NOT NULL,
                  `TanimlayanRolAdi` varchar(50) CHARACTER SET utf8mb4 NOT NULL DEFAULT '',
                  `OlusturmaTarihi` datetime(6) NOT NULL,
                  `AktifMi` tinyint(1) NOT NULL DEFAULT 1,
                  PRIMARY KEY (`Id`),
                  KEY `IX_BireyselSureIstisnalari_KullaniciId` (`KullaniciId`, `IslemTuru`, `AktifMi`),
                  CONSTRAINT `FK_BireyselSureIstisnalari_Kullanici` FOREIGN KEY (`KullaniciId`) REFERENCES `Kullanicilar` (`Id`) ON DELETE CASCADE
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
                """);
        }
    }
}