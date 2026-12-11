using System;
using System.Data;
using Microsoft.EntityFrameworkCore;

namespace ATOSIS.Data
{
    public static class DbMigration202608BasvuruFaaliyet
    {
        public static void Apply(AppDbContext db)
        {
            db.Database.ExecuteSqlRaw("""
                CREATE TABLE IF NOT EXISTS `BasvuruFaaliyetleri` (
                  `Id` int NOT NULL AUTO_INCREMENT,
                  `BasvurularId` int NOT NULL,
                  `KategoriKodu` varchar(40) CHARACTER SET utf8mb4 NOT NULL DEFAULT '',
                  `MaddeKodu` varchar(40) CHARACTER SET utf8mb4 NOT NULL DEFAULT '',
                  `FaaliyetAdi` varchar(500) CHARACTER SET utf8mb4 NOT NULL,
                  `Detay` varchar(1500) CHARACTER SET utf8mb4 NULL,
                  `Yil` int NOT NULL DEFAULT 0,
                  `KisiSayisi` int NOT NULL DEFAULT 1,
                  `YazarSirasi` int NOT NULL DEFAULT 1,
                  `BeyanPuan` decimal(6,2) NOT NULL DEFAULT 0.00,
                  `OnayPuan` decimal(6,2) NULL,
                  `Durum` varchar(30) CHARACTER SET utf8mb4 NOT NULL DEFAULT 'Beklemede',
                  `RevizeNotu` varchar(1000) CHARACTER SET utf8mb4 NULL,
                  `RevizeCevabi` varchar(1000) CHARACTER SET utf8mb4 NULL,
                  `YoksisKaynakli` tinyint(1) NOT NULL DEFAULT 0,
                  `OlusturulmaTarihi` datetime(6) NOT NULL,
                  PRIMARY KEY (`Id`),
                  KEY `IX_BasvuruFaaliyetleri_BasvurularId` (`BasvurularId`),
                  CONSTRAINT `FK_BasvuruFaaliyetleri_Basvurular` FOREIGN KEY (`BasvurularId`) REFERENCES `Basvurular` (`Id`) ON DELETE CASCADE
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
                """);

            // Basvuru_Dosyalari tablosunda BasvuruFaaliyetId kolonu yoksa ekle
            var conn = db.Database.GetDbConnection();
            bool openedHere = false;
            try
            {
                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                    openedHere = true;
                }

                using var checkCmd = conn.CreateCommand();
                checkCmd.CommandText = """
                    SELECT COUNT(*)
                    FROM INFORMATION_SCHEMA.COLUMNS
                    WHERE TABLE_SCHEMA = DATABASE()
                      AND TABLE_NAME = 'Basvuru_Dosyalari'
                      AND COLUMN_NAME = 'BasvuruFaaliyetId';
                    """;
                var exists = Convert.ToInt32(checkCmd.ExecuteScalar()) > 0;
                if (!exists)
                {
                    db.Database.ExecuteSqlRaw(
                        "ALTER TABLE `Basvuru_Dosyalari` ADD COLUMN `BasvuruFaaliyetId` int NULL;");
                }
            }
            finally
            {
                if (openedHere && conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }
    }
}