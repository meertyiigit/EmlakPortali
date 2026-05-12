-- =============================================
-- BMT-110 Bilgisayar Programlama Dönem Sonu Projesi
-- Emlak Portalı - Veritabanı Oluşturma
-- =============================================

-- Eğer veritabanı varsa sil ve yeniden oluştur
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'EmlakPortaliDB')
BEGIN
    ALTER DATABASE EmlakPortaliDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE EmlakPortaliDB;
END
GO

CREATE DATABASE EmlakPortaliDB;
GO

USE EmlakPortaliDB;
GO

PRINT 'EmlakPortaliDB veritabanı başarıyla oluşturuldu.';
GO
