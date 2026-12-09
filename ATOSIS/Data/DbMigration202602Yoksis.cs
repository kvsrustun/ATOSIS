using Microsoft.EntityFrameworkCore;

namespace ATOSIS.Data
{
    /// <summary>İlk çalıştırmada YÖKSİS önbellek tablosunu oluşturur; eski YÖKSİS sabit kural tablosunu kaldırır.</summary>
    public static class DbMigration202602Yoksis
    {
        public static void Apply(AppDbContext db)
        {
            db.Database.ExecuteSqlRaw("""
                CREATE TABLE IF NOT EXISTS `YoksisAktarimKayitlari` (
                  `Id` int NOT NULL AUTO_INCREMENT,
                  `KullaniciId` int NOT NULL,
                  `AramaMetni` varchar(300) CHARACTER SET utf8mb4 NOT NULL,
                  `ArastirmaciAdi` varchar(300) CHARACTER SET utf8mb4 NULL,
                  `FaaliyetlerJson` longtext CHARACTER SET utf8mb4 NOT NULL,
                  `OlusturulmaTarihi` datetime(6) NOT NULL,
                  `GuncellenmeTarihi` datetime(6) NOT NULL,
                  PRIMARY KEY (`Id`),
                  UNIQUE KEY `UQ_YoksisAktarim_Kullanici_Arama` (`KullaniciId`,`AramaMetni`(191)),
                  KEY `IX_YoksisAktarim_KullaniciId` (`KullaniciId`),
                  CONSTRAINT `FK_YoksisAktarim_Kullanici` FOREIGN KEY (`KullaniciId`) REFERENCES `Kullanicilar` (`Id`) ON DELETE CASCADE
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
                """);

            db.Database.ExecuteSqlRaw("DROP TABLE IF EXISTS `YoksisPuanKurallari`;");
        }
    }
}
