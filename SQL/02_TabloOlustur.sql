-- =============================================
-- BMT-110 - Emlak Portalı - Tablo Oluşturma
-- =============================================

USE EmlakPortaliDB;
GO

-- 1. İlçeler Tablosu (Ankara ilçeleri)
CREATE TABLE Ilceler (
    IlceID      INT PRIMARY KEY IDENTITY(1,1),
    IlceAdi     NVARCHAR(50) NOT NULL
);
GO

-- 2. Mülk Tipleri Tablosu
CREATE TABLE MulkTipleri (
    MulkTipID   INT PRIMARY KEY IDENTITY(1,1),
    TipAdi      NVARCHAR(50) NOT NULL
);
GO

-- 3. Kullanıcılar Tablosu
CREATE TABLE Kullanicilar (
    KullaniciID INT PRIMARY KEY IDENTITY(1,1),
    Ad          NVARCHAR(50) NOT NULL,
    Soyad       NVARCHAR(50) NOT NULL,
    Email       NVARCHAR(100) NOT NULL UNIQUE,
    Sifre       NVARCHAR(256) NOT NULL,
    Telefon     NVARCHAR(15) NULL,
    Rol         NVARCHAR(20) NOT NULL DEFAULT 'Normal',
    KayitTarihi DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- 4. İlanlar Tablosu
CREATE TABLE Ilanlar (
    IlanID          INT PRIMARY KEY IDENTITY(1,1),
    KullaniciID     INT NOT NULL,
    MulkTipID       INT NOT NULL,
    IlceID          INT NOT NULL,
    Baslik          NVARCHAR(200) NOT NULL,
    Aciklama        NVARCHAR(1000) NULL,
    Fiyat           DECIMAL(18,2) NOT NULL,
    IlanTipiEnum    NVARCHAR(20) NOT NULL,      -- 'Satilik' veya 'Kiralik'
    OdaSayisi       INT DEFAULT 0,
    Metrekare       INT DEFAULT 0,
    BinaYasi        INT DEFAULT 0,
    KatNo           INT DEFAULT 0,
    Esyali          BIT DEFAULT 0,
    Durum           NVARCHAR(20) NOT NULL DEFAULT 'Aktif',  -- Aktif, Pasif, Satildi, Kiralandi
    OlusturmaTarihi DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Ilanlar_Kullanici FOREIGN KEY (KullaniciID) REFERENCES Kullanicilar(KullaniciID),
    CONSTRAINT FK_Ilanlar_MulkTip   FOREIGN KEY (MulkTipID)   REFERENCES MulkTipleri(MulkTipID),
    CONSTRAINT FK_Ilanlar_Ilce      FOREIGN KEY (IlceID)      REFERENCES Ilceler(IlceID)
);
GO

-- 5. Favoriler Tablosu
CREATE TABLE Favoriler (
    FavoriID        INT PRIMARY KEY IDENTITY(1,1),
    KullaniciID     INT NOT NULL,
    IlanID          INT NOT NULL,
    EklenmeTarihi   DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Favoriler_Kullanici FOREIGN KEY (KullaniciID) REFERENCES Kullanicilar(KullaniciID) ON DELETE CASCADE,
    CONSTRAINT FK_Favoriler_Ilan      FOREIGN KEY (IlanID)      REFERENCES Ilanlar(IlanID) ON DELETE CASCADE,
    CONSTRAINT UQ_Favori_Unique       UNIQUE (KullaniciID, IlanID)
);
GO

PRINT 'Tüm tablolar başarıyla oluşturuldu.';
GO
