using System;
using System.Data;
using Microsoft.EntityFrameworkCore;

namespace ATOSIS.Data
{
    public static class DbMigration202610FaaliyetKisiselOy
    {
        public static void Apply(AppDbContext db)
        {
            db.Database.ExecuteSqlRaw("""
                CREATE TABLE IF NOT EXISTS `BasvuruFaaliyetDegerlendirmeleri` (
                  `Id` int NOT NULL AUTO_INCREMENT,
                  `BasvurularId` int NOT NULL,
                  `BasvuruFaaliyetId` int NOT NULL,
                  `KullaniciId` int NOT NULL,
                  `RolId` int NOT NULL,
                  `Durum` varchar(30) CHARACTER SET utf8mb4 NOT NULL DEFAULT 'Beklemede',
                  `OnayPuan` decimal(6,2) NULL,
                  `RevizeNotu` varchar(1000) CHARACTER SET utf8mb4 NULL,
                  `RevizeCevabi` varchar(2000) CHARACTER SET utf8mb4 NULL,
                  `Tarih` datetime(6) NOT NULL,
                  PRIMARY KEY (`Id`),
                  UNIQUE KEY `UX_Faaliyet_Kullanici_Rol` (`BasvuruFaaliyetId`, `KullaniciId`, `RolId`),
                  KEY `IX_BFD_BasvurularId` (`BasvurularId`),
                  CONSTRAINT `FK_BFD_Basvurular` FOREIGN KEY (`BasvurularId`) REFERENCES `Basvurular` (`Id`) ON DELETE CASCADE,
                  CONSTRAINT `FK_BFD_Faaliyet` FOREIGN KEY (`BasvuruFaaliyetId`) REFERENCES `BasvuruFaaliyetleri` (`Id`) ON DELETE CASCADE
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
                """);

            var conn = db.Database.GetDbConnection();
            bool openedHere = false;
            try
            {
                if (conn.State != ConnectionState.Open) { conn.Open(); openedHere = true; }
                using var cmd = conn.CreateCommand();
                cmd.CommandText = """
                    SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
                    WHERE TABLE_SCHEMA = DATABASE()
                      AND TABLE_NAME = 'BasvuruFaaliyetDegerlendirmeleri'
                      AND COLUMN_NAME = 'RevizeCevabi';
                    """;
                if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                {
                    db.Database.ExecuteSqlRaw(
                        "ALTER TABLE `BasvuruFaaliyetDegerlendirmeleri` ADD COLUMN `RevizeCevabi` varchar(2000) CHARACTER SET utf8mb4 NULL;");
                }
            }
            finally
            {
                if (openedHere && conn.State == ConnectionState.Open) conn.Close();
            }
        }
    }
}