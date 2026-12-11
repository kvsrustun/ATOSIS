using System;
using System.Data;
using Microsoft.EntityFrameworkCore;

namespace ATOSIS.Data
{
    public static class DbMigration202609RevizeGizlilik
    {
        public static void Apply(AppDbContext db)
        {
            db.Database.ExecuteSqlRaw("""
                CREATE TABLE IF NOT EXISTS `BasvuruRevizeMesajlari` (
                  `Id` int NOT NULL AUTO_INCREMENT,
                  `BasvuruId` int NOT NULL,
                  `BasvuruFaaliyetId` int NULL,
                  `GonderenKullaniciId` int NOT NULL,
                  `AliciKullaniciId` int NOT NULL,
                  `GonderenRol` varchar(20) CHARACTER SET utf8mb4 NOT NULL DEFAULT 'KOMISYON',
                  `Mesaj` varchar(1500) CHARACTER SET utf8mb4 NOT NULL,
                  `TaslakMi` tinyint(1) NOT NULL DEFAULT 0,
                  `OlusturulmaTarihi` datetime(6) NOT NULL,
                  PRIMARY KEY (`Id`),
                  KEY `IX_BasvuruRevizeMesajlari_BasvuruId` (`BasvuruId`),
                  KEY `IX_BasvuruRevizeMesajlari_Taraflar` (`BasvuruId`, `GonderenKullaniciId`, `AliciKullaniciId`),
                  CONSTRAINT `FK_RevizeMesaj_Basvurular` FOREIGN KEY (`BasvuruId`) REFERENCES `Basvurular` (`Id`) ON DELETE CASCADE
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
                """);

            EnsureColumn(db, "Basvurular", "BirimRevizeSayisi", "ALTER TABLE `Basvurular` ADD COLUMN `BirimRevizeSayisi` int NOT NULL DEFAULT 0;");
            EnsureColumn(db, "Basvurular", "AtddikRevizeSayisi", "ALTER TABLE `Basvurular` ADD COLUMN `AtddikRevizeSayisi` int NOT NULL DEFAULT 0;");
            EnsureColumn(db, "Bildirimler", "HedefRolId", "ALTER TABLE `Bildirimler` ADD COLUMN `HedefRolId` int NULL;");
        }

        private static void EnsureColumn(AppDbContext db, string table, string column, string alterSql)
        {
            var conn = db.Database.GetDbConnection();
            bool openedHere = false;
            try
            {
                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                    openedHere = true;
                }
                using var cmd = conn.CreateCommand();
                cmd.CommandText = $"""
                    SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
                    WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = '{table}' AND COLUMN_NAME = '{column}';
                    """;
                if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                {
                    db.Database.ExecuteSqlRaw(alterSql);
                }
            }
            finally
            {
                if (openedHere && conn.State == ConnectionState.Open) conn.Close();
            }
        }
    }
}