-- =============================================
-- BMT-110 - Emlak Portalı - Stored Procedures
-- =============================================

USE EmlakPortaliDB;
GO

-- 1. İlan Filtreleme Stored Procedure
CREATE OR ALTER PROCEDURE sp_IlanlariFiltrele
    @IlceID INT = NULL,
    @MulkTipID INT = NULL,
    @IlanTipi NVARCHAR(20) = NULL,
    @MinFiyat DECIMAL(18,2) = NULL,
    @MaxFiyat DECIMAL(18,2) = NULL,
    @MinOdaSayisi INT = NULL
AS
BEGIN
    SELECT i.IlanID, i.Baslik, i.Fiyat, i.IlanTipiEnum, i.OdaSayisi,
           i.Metrekare, i.BinaYasi, i.Durum, i.OlusturmaTarihi,
           il.IlceAdi, mt.TipAdi,
           k.Ad + ' ' + k.Soyad AS IlanSahibi
    FROM Ilanlar i
    INNER JOIN Ilceler il ON i.IlceID = il.IlceID
    INNER JOIN MulkTipleri mt ON i.MulkTipID = mt.MulkTipID
    INNER JOIN Kullanicilar k ON i.KullaniciID = k.KullaniciID
    WHERE i.Durum = 'Aktif'
      AND (@IlceID IS NULL OR i.IlceID = @IlceID)
      AND (@MulkTipID IS NULL OR i.MulkTipID = @MulkTipID)
      AND (@IlanTipi IS NULL OR i.IlanTipiEnum = @IlanTipi)
      AND (@MinFiyat IS NULL OR i.Fiyat >= @MinFiyat)
      AND (@MaxFiyat IS NULL OR i.Fiyat <= @MaxFiyat)
      AND (@MinOdaSayisi IS NULL OR i.OdaSayisi >= @MinOdaSayisi)
    ORDER BY i.OlusturmaTarihi DESC;
END
GO

-- 2. Kullanıcı Giriş Doğrulama
CREATE OR ALTER PROCEDURE sp_KullaniciGiris
    @Email NVARCHAR(100),
    @SifreHash NVARCHAR(256)
AS
BEGIN
    SELECT KullaniciID, Ad, Soyad, Email, Telefon, Rol, KayitTarihi
    FROM Kullanicilar
    WHERE Email = @Email AND Sifre = @SifreHash;
END
GO

-- 3. Yeni İlan Ekleme
CREATE OR ALTER PROCEDURE sp_IlanEkle
    @KullaniciID INT,
    @MulkTipID INT,
    @IlceID INT,
    @Baslik NVARCHAR(200),
    @Aciklama NVARCHAR(1000),
    @Fiyat DECIMAL(18,2),
    @IlanTipi NVARCHAR(20),
    @OdaSayisi INT,
    @Metrekare INT,
    @BinaYasi INT,
    @KatNo INT,
    @Esyali BIT
AS
BEGIN
    INSERT INTO Ilanlar (KullaniciID, MulkTipID, IlceID, Baslik, Aciklama,
                         Fiyat, IlanTipiEnum, OdaSayisi, Metrekare, BinaYasi,
                         KatNo, Esyali, Durum, OlusturmaTarihi)
    VALUES (@KullaniciID, @MulkTipID, @IlceID, @Baslik, @Aciklama,
            @Fiyat, @IlanTipi, @OdaSayisi, @Metrekare, @BinaYasi,
            @KatNo, @Esyali, 'Aktif', GETDATE());

    SELECT SCOPE_IDENTITY() AS YeniIlanID;
END
GO

-- 4. İlan Durumu Güncelleme
CREATE OR ALTER PROCEDURE sp_IlanDurumGuncelle
    @IlanID INT,
    @YeniDurum NVARCHAR(20)
AS
BEGIN
    UPDATE Ilanlar
    SET Durum = @YeniDurum
    WHERE IlanID = @IlanID;
END
GO

-- 5. Dashboard İstatistikleri
CREATE OR ALTER PROCEDURE sp_DashboardIstatistik
AS
BEGIN
    SELECT 
        (SELECT COUNT(*) FROM Ilanlar WHERE Durum = 'Aktif') AS AktifIlanSayisi,
        (SELECT COUNT(*) FROM Kullanicilar) AS ToplamKullanici,
        (SELECT COUNT(*) FROM Ilanlar WHERE IlanTipiEnum = 'Satilik' AND Durum = 'Aktif') AS SatilikSayisi,
        (SELECT COUNT(*) FROM Ilanlar WHERE IlanTipiEnum = 'Kiralik' AND Durum = 'Aktif') AS KiralikSayisi;
END
GO

PRINT 'Stored Procedure''ler başarıyla oluşturuldu.';
GO

-- Örnek kullanım:
-- EXEC sp_IlanlariFiltrele @IlceID = 1, @MinFiyat = 1000000;
-- EXEC sp_KullaniciGiris @Email = 'admin@emlak.com', @SifreHash = '240be518...';
-- EXEC sp_DashboardIstatistik;
