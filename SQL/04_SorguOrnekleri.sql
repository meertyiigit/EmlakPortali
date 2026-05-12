-- =============================================
-- BMT-110 - Emlak Portalı - Örnek SQL Sorguları
-- =============================================

USE EmlakPortaliDB;
GO

-- 1. Tüm aktif ilanları listele
SELECT i.IlanID, i.Baslik, i.Fiyat, i.IlanTipiEnum, i.Durum,
       il.IlceAdi, mt.TipAdi, k.Ad + ' ' + k.Soyad AS IlanSahibi
FROM Ilanlar i
INNER JOIN Ilceler il ON i.IlceID = il.IlceID
INNER JOIN MulkTipleri mt ON i.MulkTipID = mt.MulkTipID
INNER JOIN Kullanicilar k ON i.KullaniciID = k.KullaniciID
WHERE i.Durum = 'Aktif'
ORDER BY i.OlusturmaTarihi DESC;
GO

-- 2. Belirli bir ilçedeki ilanları getir (Çankaya)
SELECT i.Baslik, i.Fiyat, i.OdaSayisi, i.Metrekare, i.IlanTipiEnum
FROM Ilanlar i
INNER JOIN Ilceler il ON i.IlceID = il.IlceID
WHERE il.IlceAdi = N'Çankaya' AND i.Durum = 'Aktif';
GO

-- 3. Fiyat aralığına göre filtreleme
SELECT Baslik, Fiyat, IlanTipiEnum, Metrekare
FROM Ilanlar
WHERE Fiyat BETWEEN 1000000 AND 5000000
  AND Durum = 'Aktif'
ORDER BY Fiyat ASC;
GO

-- 4. İlçeye göre ilan sayısı (GROUP BY)
SELECT il.IlceAdi, COUNT(*) AS IlanSayisi
FROM Ilanlar i
INNER JOIN Ilceler il ON i.IlceID = il.IlceID
GROUP BY il.IlceAdi
ORDER BY IlanSayisi DESC;
GO

-- 5. Mülk tipine göre ortalama fiyat
SELECT mt.TipAdi, 
       COUNT(*) AS IlanSayisi,
       AVG(i.Fiyat) AS OrtalamaFiyat,
       MIN(i.Fiyat) AS EnDusukFiyat,
       MAX(i.Fiyat) AS EnYuksekFiyat
FROM Ilanlar i
INNER JOIN MulkTipleri mt ON i.MulkTipID = mt.MulkTipID
WHERE i.Durum = 'Aktif'
GROUP BY mt.TipAdi;
GO

-- 6. Kullanıcının favori ilanları
SELECT k.Ad + ' ' + k.Soyad AS Kullanici, i.Baslik, i.Fiyat, f.EklenmeTarihi
FROM Favoriler f
INNER JOIN Kullanicilar k ON f.KullaniciID = k.KullaniciID
INNER JOIN Ilanlar i ON f.IlanID = i.IlanID
ORDER BY f.EklenmeTarihi DESC;
GO

-- 7. En son eklenen 5 ilan
SELECT TOP 5 i.Baslik, i.Fiyat, il.IlceAdi, i.OlusturmaTarihi
FROM Ilanlar i
INNER JOIN Ilceler il ON i.IlceID = il.IlceID
WHERE i.Durum = 'Aktif'
ORDER BY i.OlusturmaTarihi DESC;
GO

-- 8. Satılık ve kiralık ilan dağılımı
SELECT IlanTipiEnum, COUNT(*) AS Adet
FROM Ilanlar
WHERE Durum = 'Aktif'
GROUP BY IlanTipiEnum;
GO

-- 9. Belirli bir kullanıcının ilanları
SELECT i.Baslik, i.Fiyat, i.Durum, mt.TipAdi
FROM Ilanlar i
INNER JOIN MulkTipleri mt ON i.MulkTipID = mt.MulkTipID
WHERE i.KullaniciID = 1;
GO

-- 10. Eşyalı kiralık daireler
SELECT i.Baslik, i.Fiyat, i.Metrekare, il.IlceAdi
FROM Ilanlar i
INNER JOIN Ilceler il ON i.IlceID = il.IlceID
WHERE i.Esyali = 1 AND i.IlanTipiEnum = 'Kiralik' AND i.Durum = 'Aktif';
GO
