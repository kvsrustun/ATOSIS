CREATE DATABASE atosis;
USE atosis;
CREATE TABLE Unvanlar (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    UnvanAdi VARCHAR(100) NOT NULL,
    Katsayi DECIMAL(3,2) NOT NULL
);
CREATE TABLE Nitelikler (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    NitelikAdi VARCHAR(50) NOT NULL UNIQUE,
    Katsayi DECIMAL(4,2) NOT NULL
);

INSERT INTO Nitelikler (NitelikAdi, Katsayi)
VALUES 
('Uluslararası', 1.00),
('Ulusal', 0.50);
INSERT INTO Unvanlar (UnvanAdi, Katsayi) VALUES
('Profesör Dr.', 1.50),
('Doçent Dr.', 1.30),
('Doktor Öğretim Üyesi', 1.20),
('Araştırma Görevlisi Dr.', 1.10),
('Araştırma Görevlisi', 1.00),
('Öğretim Görevlisi Dr.', 1.10),
('Öğretim Görevlisi', 1.00);

CREATE TABLE Fakulteler (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Fakultesi VARCHAR(150) NOT NULL
);

INSERT INTO Fakulteler (Fakultesi) VALUES
('Eğitim Bilimleri'),
('Fen Bilimleri ve Matematik'),
('Filoloji'),
('Güzel Sanatlar'),
('İlahiyat'),
('Mühendislik'),
('Sağlık Bilimleri'),
('Sosyal, Beşeri ve İdari Bilimler'),
('Ziraat, Orman ve Su Ürünleri'),
('Spor Bilimleri');



CREATE TABLE Bolumler (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Bolum VARCHAR(150) NOT NULL,
    FakultesiId INT,
    FOREIGN KEY (FakultesiId) REFERENCES Fakulteler(Id)
);

INSERT INTO Bolumler (Bolum, FakultesiId) VALUES
('Bilgisayar Mühendisliği', 6),
('Makine Mühendisliği', 6),
('Matematik', 2),
('Fizik', 2),
('Kimya', 2),
('Türk Dili ve Edebiyatı', 3);


CREATE TABLE Kullanicilar (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Email VARCHAR(255) NOT NULL UNIQUE,
    SifreHash VARCHAR(255) NOT NULL,
    Ad VARCHAR(100),
    Soyad VARCHAR(100),
    Aktif BIT DEFAULT 1,
    UnvanId INT,
    FakultesiId INT,
    BolumId INT,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    SonGiris DATETIME,
    FOREIGN KEY (UnvanId) REFERENCES Unvanlar(Id),
    FOREIGN KEY (FakultesiId) REFERENCES Fakulteler(Id),
    FOREIGN KEY (BolumId) REFERENCES Bolumler(Id)
);


INSERT INTO Kullanicilar 
(Email, SifreHash, Ad, Soyad, Aktif, UnvanId, FakultesiId, BolumId)
VALUES
('ayse.yilmaz@giresun.edu.tr', '12345', 
 'Ayşe', 'Yılmaz', 1, 1, 6, 1); 
-- UnvanId=1 Profesör, FakultesiId=6 Mühendislik, BolumId=1 Bilgisayar Mühendisliği



INSERT INTO Kullanicilar 
(Email, SifreHash, Ad, Soyad, Aktif, UnvanId, FakultesiId, BolumId)
VALUES
('ali.demir@giresun.edu.tr', '12345', 
 'Ali', 'Demir', 1, 5, 3, 6);


CREATE TABLE Indeksler (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    IndeksAdi VARCHAR(50) NOT NULL UNIQUE
);


CREATE TABLE QSiniflari (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    IndeksId INT NOT NULL,
    QSinifi VARCHAR(2) NOT NULL,
    Katsayi DECIMAL(4,2) NOT NULL,
    FOREIGN KEY (IndeksId) REFERENCES Indeksler(Id) ON DELETE CASCADE
);


CREATE TABLE IndeksKatsayilari (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    IndeksId INT NOT NULL,
    Katsayi DECIMAL(4,2) NOT NULL,
    FOREIGN KEY (IndeksId) REFERENCES Indeksler(Id) ON DELETE CASCADE
);


INSERT INTO Indeksler (IndeksAdi) VALUES
('SCI'),
('SSCI'),
('AHCI'),
('ULAKBİM'),
('Alan Indeksi'),
('Diger');




CREATE TABLE Roller (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    RolAdi VARCHAR(100) NOT NULL
);


CREATE TABLE Akademik_Donemler (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    DonemAdi VARCHAR(150) NOT NULL,
    BaslangicTarihi DATETIME NOT NULL,
    BitisTarihi DATETIME NOT NULL,
    AktifMi BOOLEAN DEFAULT 1
);


CREATE TABLE Durum_Kodlari (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Kod VARCHAR(50) NOT NULL
);


CREATE TABLE Basvuru_Durum_Tanimlari (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    DurumKodId INT NOT NULL,
    DurumAciklamasi VARCHAR(255),
    FOREIGN KEY (DurumKodId) REFERENCES Durum_Kodlari(Id)
);


CREATE TABLE Faaliyet_Kategorileri (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    KategoriAdi VARCHAR(200) NOT NULL,
    MaksimumPuan DECIMAL(6,2) NOT NULL
);


CREATE TABLE Faaliyet_Turleri (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    KategoriId INT NOT NULL,
    TurAdi VARCHAR(200) NOT NULL,
    FOREIGN KEY (KategoriId) REFERENCES Faaliyet_Kategorileri(Id)
);


CREATE TABLE Faaliyetler (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    FaaliyetKategorileriId INT NOT NULL,
    FaaliyetTurleriId INT NOT NULL,
    YayinYil INT,
    NitelikId INT,
    FOREIGN KEY (FaaliyetKategorileriId) REFERENCES Faaliyet_Kategorileri(Id),
    FOREIGN KEY (FaaliyetTurleriId) REFERENCES Faaliyet_Turleri(Id),
    FOREIGN KEY (NitelikId) REFERENCES Nitelikler(Id)
);


CREATE TABLE Makale (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    FaaliyetlerId INT NOT NULL,
    IndeksId INT,
    QSinifiId INT,
    YazarSirasi INT,
    YazarSayisi INT,
    FOREIGN KEY (FaaliyetlerId) REFERENCES Faaliyetler(Id),
    FOREIGN KEY (IndeksId) REFERENCES Indeksler(Id),
    FOREIGN KEY (QSinifiId) REFERENCES QSiniflari(Id)
);


CREATE TABLE Kitap_Kitap_Bolumu (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    FaaliyetlerId INT NOT NULL,
    YayıneviTuru VARCHAR(150),
    KitapRol VARCHAR(150),
    ISBN VARCHAR(50),
    FOREIGN KEY (FaaliyetlerId) REFERENCES Faaliyetler(Id)
);


CREATE TABLE Dergi_Editorlugu (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    FaaliyetlerId INT NOT NULL,
    Rol VARCHAR(150),
    IndekslerId INT,
    FOREIGN KEY (FaaliyetlerId) REFERENCES Faaliyetler(Id),
    FOREIGN KEY (IndekslerId) REFERENCES Indeksler(Id)
);


CREATE TABLE Ses_Goruntu_Kaydi (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    FaaliyetlerId INT NOT NULL,
    Tur VARCHAR(150),
    FOREIGN KEY (FaaliyetlerId) REFERENCES Faaliyetler(Id)
);


CREATE TABLE Komisyon_Turleri (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    TurAdi VARCHAR(150) NOT NULL
);


CREATE TABLE Komisyonlar (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    KomisyonTurId INT NOT NULL,
    FakulteId INT,
    BolumId INT,
    AktifMi BOOLEAN DEFAULT 1,
    FOREIGN KEY (KomisyonTurId) REFERENCES Komisyon_Turleri(Id),
    FOREIGN KEY (FakulteId) REFERENCES Fakulteler(Id),
    FOREIGN KEY (BolumId) REFERENCES Bolumler(Id)
);


CREATE TABLE Komisyon_Uyelik_Turleri (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    TurAdi VARCHAR(100) NOT NULL
);


CREATE TABLE Komisyon_Uyeleri (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    KomisyonId INT NOT NULL,
    KullaniciId INT NOT NULL,
    UyelikTuruId INT NOT NULL,
    FOREIGN KEY (KomisyonId) REFERENCES Komisyonlar(Id),
    FOREIGN KEY (KullaniciId) REFERENCES Kullanicilar(Id),
    FOREIGN KEY (UyelikTuruId) REFERENCES Komisyon_Uyelik_Turleri(Id)
);


CREATE TABLE Basvurular (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    KullaniciId INT NOT NULL,
    DonemId INT NOT NULL,
    DurumId INT NOT NULL,
    BeyanEdilenPuan DECIMAL(6,2),
    OnaylananPuan DECIMAL(6,2),
    OlusturulmaTarihi DATETIME DEFAULT CURRENT_TIMESTAMP,
    GuncellemeTarihi DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (KullaniciId) REFERENCES Kullanicilar(Id),
    FOREIGN KEY (DonemId) REFERENCES Akademik_Donemler(Id),
    FOREIGN KEY (DurumId) REFERENCES Basvuru_Durum_Tanimlari(Id)
);


CREATE TABLE Basvuru_Dosyalari (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    BasvurularId INT NOT NULL,
    DosyaYolu VARCHAR(500) NOT NULL,
    DosyaAdi VARCHAR(255),
    YuklemeTarihi DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (BasvurularId) REFERENCES Basvurular(Id)
);


CREATE TABLE Basvuru_Hareketleri (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    BasvuruId INT NOT NULL,
    IslemYapanKullaniciId INT NOT NULL,
    EskiDurumId INT,
    YeniDurumId INT NOT NULL,
    Aciklama TEXT,
    IslemTarihi DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (BasvuruId) REFERENCES Basvurular(Id),
    FOREIGN KEY (IslemYapanKullaniciId) REFERENCES Kullanicilar(Id),
    FOREIGN KEY (EskiDurumId) REFERENCES Basvuru_Durum_Tanimlari(Id),
    FOREIGN KEY (YeniDurumId) REFERENCES Basvuru_Durum_Tanimlari(Id)
);


INSERT INTO Roller (RolAdi)
VALUES
('Standart Kullanıcı'),
('Yetkili Kullanıcı'),
('Birim Komisyon Üyesi'),
('Akademik Teşvik Düzenleme, Denetleme ve İtiraz Komisyonu'),
('Admin');


CREATE TABLE Kullanici_Roller (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    KullaniciId INT NOT NULL,
    RolId INT NOT NULL,

    FOREIGN KEY (KullaniciId) REFERENCES Kullanicilar(Id),
    FOREIGN KEY (RolId) REFERENCES Roller(Id)
);

INSERT INTO Kullanici_Roller (KullaniciId, RolId)
VALUES (1, 1);

INSERT INTO Kullanici_Roller (KullaniciId, RolId)
VALUES (1, 3);

INSERT INTO Kullanici_Roller (KullaniciId, RolId)
VALUES (2, 1);

CREATE TABLE Yetkiler (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    YetkiAdi VARCHAR(150) NOT NULL
);


INSERT INTO Yetkiler (YetkiAdi)
VALUES
('Başvuru Yap'),
('Başvuruyu Sil'),
('Başvuruyu Görüntüle'),
('Sonucu İtiraz Et'),
('Dosya Ekle'),
('Dosya Sil'),
('Komisyon Oluştur'),
('Komisyona Üye Ekle'),
('Komisyondan Üye Sil'),
('Başvuruyu Onayla'),
('Başvuruyu Reddet'),
('Kullanıcı Listele'),
('Başvuruları Listele'),
('Revize İste'),
('Şerh Düş'),
('Yetkilendirme Yap'),
('İstatistiksel Hesaplama Yap');


CREATE TABLE Rol_Yetkileri (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    RolId INT NOT NULL,
    YetkiId INT NOT NULL,

    FOREIGN KEY (RolId) REFERENCES Roller(Id),
    FOREIGN KEY (YetkiId) REFERENCES Yetkiler(Id)
);


INSERT INTO Rol_Yetkileri (RolId, YetkiId)
VALUES
(1, 1),
(1, 2),
(1, 3),
(1, 4),
(1, 5),
(1, 6);


INSERT INTO Rol_Yetkileri (RolId, YetkiId)
VALUES
(2, 3),
(2, 7),
(2, 8),
(2, 9),
(2, 12),
(2, 13);

INSERT INTO Rol_Yetkileri (RolId, YetkiId)
VALUES
(3, 3),
(3, 10),
(3, 11),
(3, 13),
(3, 14),
(3, 15);

INSERT INTO Rol_Yetkileri (RolId, YetkiId)
VALUES
(4, 3),
(4, 10),
(4, 11),
(4, 13),
(4, 14),
(4, 15);


INSERT INTO Rol_Yetkileri (RolId, YetkiId)
VALUES
(5, 2),
(5, 3),
(5, 7),
(5, 8),
(5, 9),
(5, 10),
(5, 11),
(5, 12),
(5, 13),
(5, 14),
(5, 15),
(5, 16),
(5, 17);




INSERT INTO QSiniflari (IndeksId, QSinifi, Katsayi) VALUES
((SELECT Id FROM Indeksler WHERE IndeksAdi='SCI'), 'Q1', 1.0),
((SELECT Id FROM Indeksler WHERE IndeksAdi='SCI'), 'Q2', 0.8),
((SELECT Id FROM Indeksler WHERE IndeksAdi='SCI'), 'Q3', 0.6),
((SELECT Id FROM Indeksler WHERE IndeksAdi='SCI'), 'Q4', 0.4);

INSERT INTO QSiniflari (IndeksId, QSinifi, Katsayi) VALUES
((SELECT Id FROM Indeksler WHERE IndeksAdi='SSCI'), 'Q1', 1.0),
((SELECT Id FROM Indeksler WHERE IndeksAdi='SSCI'), 'Q2', 0.8),
((SELECT Id FROM Indeksler WHERE IndeksAdi='SSCI'), 'Q3', 0.6),
((SELECT Id FROM Indeksler WHERE IndeksAdi='SSCI'), 'Q4', 0.4);

INSERT INTO QSiniflari (IndeksId, QSinifi, Katsayi) VALUES
((SELECT Id FROM Indeksler WHERE IndeksAdi='AHCI'), 'Q1', 1.0),
((SELECT Id FROM Indeksler WHERE IndeksAdi='AHCI'), 'Q2', 0.8),
((SELECT Id FROM Indeksler WHERE IndeksAdi='AHCI'), 'Q3', 0.6),
((SELECT Id FROM Indeksler WHERE IndeksAdi='AHCI'), 'Q4', 0.4);

INSERT INTO IndeksKatsayilari (IndeksId, Katsayi) VALUES
((SELECT Id FROM Indeksler WHERE IndeksAdi='ULAKBİM'), 0.7),
((SELECT Id FROM Indeksler WHERE IndeksAdi='Alan Indeksi'), 0.5),
((SELECT Id FROM Indeksler WHERE IndeksAdi='Diger'), 0.3);



use ATOSIS;
INSERT INTO Durum_Kodlari (Kod) VALUES 
('YENI'), ('INCELEME'), ('ONAY'), ('RED'), ('REVIZE');


INSERT INTO Basvuru_Durum_Tanimlari (DurumKodId, DurumAciklamasi) VALUES
(1, 'Yeni Başvuru'),
(2, 'İncelemede'),
(3, 'Onaylandı'),
(4, 'Reddedildi'),
(5, 'Revize İstendi');


INSERT INTO Akademik_Donemler (DonemAdi, BaslangicTarihi, BitisTarihi, AktifMi) 
VALUES ('2024 Yılı Akademik Teşvik Dönemi', '2025-01-01', '2026-02-01', 1);

ALTER TABLE Basvurular ADD BasvuruKod VARCHAR(20);

USE ATOSIS;

CREATE TABLE Basvuru_Degerlendirme_Notlari (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    BasvuruId INT NOT NULL,
    Aciklama TEXT,
    IslemTarihi DATETIME DEFAULT CURRENT_TIMESTAMP,
    DurumId INT, -- Hangi durumdayken bu not yazıldı (Red/Revize)
    FOREIGN KEY (BasvuruId) REFERENCES Basvurular(Id)
);



INSERT IGNORE INTO komisyon_uyelik_turleri (Id, TurAdi) VALUES (1, 'Komisyon Başkanı'), (2, 'Komisyon Üyesi');


INSERT IGNORE INTO komisyon_turleri (Id, TurAdi) VALUES (1, 'Birim Akademik Teşvik Komisyonu');
INSERT IGNORE INTO komisyon_turleri (Id, TurAdi) VALUES (2, 'Akademik Teşvik Düzenleme, Denetleme ve İtiraz Komisyonu');


INSERT IGNORE INTO komisyonlar (Id, KomisyonTurId, FakulteId, AktifMi) VALUES (1, 1, 6, 1);


INSERT INTO atosis.komisyon_uyeleri (KomisyonId, KullaniciId, UyelikTuruId) 
VALUES (1, 1, 1);

INSERT INTO atosis.kullanicilar 
(Email, SifreHash, Ad, Soyad, Aktif, UnvanId, FakultesiId, BolumId)
VALUES
('mehmet.oz@giresun.edu.tr', '12345', 'Mehmet', 'Öz', 1, 2, 6, 1);

SELECT Id FROM atosis.kullanicilar WHERE Email = 'mehmet.oz@giresun.edu.tr';


INSERT INTO atosis.kullanici_roller (KullaniciId, RolId) 
VALUES (3, 1);


INSERT INTO atosis.komisyon_uyeleri (KomisyonId, KullaniciId, UyelikTuruId) 
VALUES (1, 3, 2);


INSERT INTO atosis.kullanicilar 
(Email, SifreHash, Ad, Soyad, Aktif, UnvanId, FakultesiId, BolumId)
VALUES
('elif.demir@giresun.edu.tr', '12345', 'Elif', 'Demir', 1, 3, 6, 1);


SELECT Id FROM atosis.kullanicilar WHERE Email = 'elif.demir@giresun.edu.tr';



INSERT INTO atosis.kullanici_roller (KullaniciId, RolId) 
VALUES (4, 1);


INSERT INTO atosis.komisyon_uyeleri (KomisyonId, KullaniciId, UyelikTuruId) 
VALUES (1, 4, 2);


INSERT INTO atosis.kullanici_roller (KullaniciId, RolId) 
VALUES (3, 3);


INSERT INTO atosis.kullanici_roller (KullaniciId, RolId) 
VALUES (4, 3);
USE atosis;

CREATE TABLE Komisyon_Degerlendirmeleri (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    BasvuruId INT NOT NULL,
    KomisyonUyeId INT NOT NULL, -- Komisyon_Uyeleri.Id
    KararId INT NOT NULL, -- 3: Onay, 4: Red, 5: Revize
    Aciklama TEXT,
    DegerlendirmeTarihi DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (BasvuruId) REFERENCES Basvurular(Id),
    FOREIGN KEY (KomisyonUyeId) REFERENCES Komisyon_Uyeleri(Id),
    UNIQUE KEY UQ_BasvuruUye (BasvuruId, KomisyonUyeId) 
);


ALTER TABLE Basvurular ADD COLUMN 
    KomisyonKararId INT NULL COMMENT '3: Onay, 4: Red, 5: Revize - Başkanın son kararı',
ADD COLUMN 
    SonKararTarihi DATETIME NULL,
ADD COLUMN 
    SonKararAciklama TEXT NULL;

ALTER TABLE Basvuru_Dosyalari ADD COLUMN DosyaTuru VARCHAR(50) NULL;

INSERT INTO kullanicilar (Email, SifreHash, Ad, Soyad, Aktif, UnvanId, FakultesiId, BolumId) 
VALUES ('sinem.celebi@giresun.edu.tr', '12345', 'Sinem', 'Çelebi', 1, 1, 6, 1);


SET @yeniKullaniciId = LAST_INSERT_ID();


INSERT INTO kullanici_roller (KullaniciId, RolId) VALUES (@yeniKullaniciId, 1);


INSERT INTO kullanici_roller (KullaniciId, RolId) VALUES (@yeniKullaniciId, 4);


INSERT INTO komisyonlar (KomisyonTurId, FakulteId, BolumId, AktifMi) 
VALUES (1, 6, NULL, 1);


SET @komisyonId = LAST_INSERT_ID();



INSERT INTO komisyon_uyeleri (KomisyonId, KullaniciId, UyelikTuruId) 
VALUES (@komisyonId, @yeniKullaniciId, 2);



USE atosis;
INSERT INTO Durum_Kodlari (Id, Kod) 
VALUES (6, 'TAMAMLANDI');

USE atosis;
INSERT INTO Basvuru_Durum_Tanimlari (Id, DurumKodId, DurumAciklamasi) 
VALUES (6, 6, 'Birim Komisyonu Süreci Tamamlandı');

use atosis;
ALTER TABLE Basvuru_Dosyalari ADD COLUMN RevizeNotu TEXT NULL;


USE atosis;

INSERT IGNORE INTO Roller (Id, RolAdi) VALUES (6, 'Sekreterya');


CREATE TABLE IF NOT EXISTS Duyurular (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Baslik VARCHAR(200) NOT NULL,
    Icerik TEXT NOT NULL,
    OlusturmaTarihi DATETIME DEFAULT CURRENT_TIMESTAMP
);


INSERT INTO Kullanicilar (Email, SifreHash, Ad, Soyad, Aktif, UnvanId, FakultesiId, BolumId)
VALUES ('ahmet.yildirim@giresun.edu.tr', '12345', 'Ahmet', 'Yıldırım', 1, 1, 1, 1);


INSERT INTO Kullanici_Roller (KullaniciId, RolId)
VALUES (LAST_INSERT_ID(), 6);

USE atosis;

ALTER TABLE Duyurular ADD COLUMN Url VARCHAR(2000) NULL;


CREATE TABLE SurecTakvimleri (
    Id INT NOT NULL AUTO_INCREMENT,
    DonemId INT NOT NULL,
    BasvuruBaslangic DATETIME NOT NULL,
    BasvuruBitis DATETIME NOT NULL,
    BirimIncelemeBaslangic DATETIME NOT NULL,
    BirimIncelemeBitis DATETIME NOT NULL,
    BirimEvrakTeslimSon DATETIME NOT NULL,
    AtddikIlkIncelemeBaslangic DATETIME NOT NULL,
    AtddikIlkIncelemeBitis DATETIME NOT NULL,
    OnSonucIlanTarihi DATETIME NOT NULL,
    ItirazBaslangic DATETIME NOT NULL,
    ItirazBitis DATETIME NOT NULL,
    ItirazDegerlendirmeBaslangic DATETIME NOT NULL,
    ItirazDegerlendirmeBitis DATETIME NOT NULL,
    KesinSonucIlanTarihi DATETIME NOT NULL,
    PRIMARY KEY (Id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Boş kalmasın diye içine örnek bir veri 
INSERT INTO SurecTakvimleri 
(DonemId, BasvuruBaslangic, BasvuruBitis, BirimIncelemeBaslangic, BirimIncelemeBitis, BirimEvrakTeslimSon, AtddikIlkIncelemeBaslangic, AtddikIlkIncelemeBitis, OnSonucIlanTarihi, ItirazBaslangic, ItirazBitis, ItirazDegerlendirmeBaslangic, ItirazDegerlendirmeBitis, KesinSonucIlanTarihi)
VALUES 
(1, '2025-01-05 00:00:00', '2025-01-15 23:59:59', '2025-01-16 00:00:00', '2025-01-19 23:59:59', '2025-01-20 17:00:00', '2025-01-21 00:00:00', '2025-01-23 23:59:59', '2025-01-26 09:00:00', '2025-01-27 00:00:00', '2025-02-02 23:59:59', '2025-02-03 00:00:00', '2025-02-05 23:59:59', '2025-02-06 09:00:00');


USE atosis;
ALTER TABLE Komisyon_Uyeleri ADD COLUMN AktifMi BOOLEAN DEFAULT 1;

USE ATOSİS;
INSERT INTO `basvuru_durum_tanimlari` (`Id`, `DurumKodId`, `DurumAciklamasi`) 
VALUES (7, 7, 'İtiraz Edildi');
USE ATOSİS;
INSERT INTO `durum_kodlari` (`Id`, `Kod`) VALUES (7, 'İtiraz');


UPDATE Kullanicilar 
SET FakultesiId = 6, BolumId = 1 
WHERE Email = 'ali.demir@giresun.edu.tr';

ALTER TABLE SurecTakvimleri 
ADD COLUMN BirimEvrakTeslimBaslangic DATETIME NOT NULL DEFAULT '2000-01-01 00:00:00',
ADD COLUMN BirimEvrakTeslimBitis DATETIME NOT NULL DEFAULT '2000-01-01 00:00:00',
ADD COLUMN OnSonucIlanBaslangic DATETIME NOT NULL DEFAULT '2000-01-01 00:00:00',
ADD COLUMN OnSonucIlanBitis DATETIME NOT NULL DEFAULT '2000-01-01 00:00:00';


USE atosis;

-- Erkan Güler Kullanıcısını Ekle
-- (UnvanId: 1 -> Profesör, FakultesiId: 6 -> Mühendislik, BolumId: 1 -> Bilgisayar Mühendisliği)
INSERT INTO Kullanicilar (Email, SifreHash, Ad, Soyad, Aktif, UnvanId, FakultesiId, BolumId)
VALUES ('erkan.guler@giresun.edu.tr', '12345', 'Erkan', 'Güler', 1, 1, 6, 1);


SET @sonKullaniciId = LAST_INSERT_ID();


INSERT INTO Kullanici_Roller (KullaniciId, RolId)
VALUES (@sonKullaniciId, 1);


USE atosis;

UPDATE Kullanicilar 
SET UnvanId = 3 
WHERE Email = 'erkan.guler@giresun.edu.tr';


USE atosis;

INSERT INTO Unvanlar (UnvanAdi, Katsayi) 
VALUES ('Sekreterya', 0.00);

UPDATE Kullanicilar 
SET UnvanId = (SELECT Id FROM Unvanlar WHERE UnvanAdi = 'Sekreterya')
WHERE Email = 'ahmet.yildirim@giresun.edu.tr';


USE atosis;

INSERT INTO Kullanicilar (Email, SifreHash, Ad, Soyad, Aktif, UnvanId, FakultesiId, BolumId)
VALUES ('sistem.admin@giresun.edu.tr', '12345', 'Sistem', 'Admini', 1, 1, 1, 1);

SET @adminId = LAST_INSERT_ID();
INSERT INTO Kullanici_Roller (KullaniciId, RolId) VALUES (@adminId, 5);

INSERT IGNORE INTO Roller (Id, RolAdi) VALUES (6, 'Sekreterya');

ALTER TABLE Basvurular ADD COLUMN BeyanOnay TINYINT(1) NOT NULL DEFAULT 0;

CREATE TABLE SistemLoglari (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    KullaniciId INT NULL,
    Islem VARCHAR(100) NOT NULL,
    Detay TEXT NOT NULL,
    TabloAdi VARCHAR(50) NULL,
    KayitId INT NULL,
    Tarih DATETIME NOT NULL,
    IpAdresi VARCHAR(45) NULL,
    CONSTRAINT FK_SistemLoglari_Kullanicilar FOREIGN KEY (KullaniciId) REFERENCES Kullanicilar(Id)
);


use atosis;
CREATE TABLE `SystemLogs` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Level` varchar(50) DEFAULT NULL,
  `Message` longtext,
  `StackTrace` longtext,
  `Timestamp` datetime NOT NULL,
  `UserId` varchar(100) DEFAULT NULL,
  `IpAddress` varchar(50) DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

use atosis;
INSERT INTO Roller (Id, RolAdi) VALUES (7, 'Süper Kullanıcı');

use atosis;
INSERT INTO Kullanicilar (Ad, Soyad, Email, SifreHash, UnvanId, FakultesiId, BolumId, Aktif) 
VALUES ('Süper','Kullanıcı', 'super.kullanici@giresun.edu.tr', 12345,1,1,1,1);

use atosis;
INSERT INTO Kullanici_Roller (KullaniciId, RolId) VALUES (8, 7);