using Microsoft.EntityFrameworkCore;

namespace ATOSIS.Data
{
    public static class DbMigration202606Bildirim
    {
        public static void Apply(AppDbContext db)
        {
            db.Database.ExecuteSqlRaw("""
                CREATE TABLE IF NOT EXISTS `Bildirimler` (
                  `Id` int NOT NULL AUTO_INCREMENT,
                  `KullaniciId` int NOT NULL,
                  `BasvuruId` int NULL,
                  `Tip` varchar(50) CHARACTER SET utf8mb4 NOT NULL DEFAULT '',
                  `Baslik` varchar(200) CHARACTER SET utf8mb4 NOT NULL,
                  `Mesaj` varchar(1000) CHARACTER SET utf8mb4 NOT NULL,
                  `HedefView` varchar(50) CHARACTER SET utf8mb4 NOT NULL DEFAULT 'dashboard',
                  `OkunduMu` tinyint(1) NOT NULL DEFAULT 0,
                  `OlusturmaTarihi` datetime(6) NOT NULL,
                  PRIMARY KEY (`Id`),
                  KEY `IX_Bildirimler_KullaniciId` (`KullaniciId`),
                  KEY `IX_Bildirimler_OkunduMu` (`KullaniciId`, `OkunduMu`),
                  CONSTRAINT `FK_Bildirimler_Kullanici` FOREIGN KEY (`KullaniciId`) REFERENCES `Kullanicilar` (`Id`) ON DELETE CASCADE,
                  CONSTRAINT `FK_Bildirimler_Basvuru` FOREIGN KEY (`BasvuruId`) REFERENCES `Basvurular` (`Id`) ON DELETE SET NULL
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
                """);
        }
    }
}
