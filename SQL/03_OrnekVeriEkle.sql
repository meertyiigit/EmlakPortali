-- =============================================
-- BMT-110 - Emlak Portalı - Örnek Veri Ekleme
-- =============================================

USE EmlakPortaliDB;
GO

-- Ankara İlçeleri
INSERT INTO Ilceler (IlceAdi) VALUES
(N'Çankaya'), (N'Keçiören'), (N'Mamak'), (N'Yenimahalle'),
(N'Etimesgut'), (N'Sincan'), (N'Altındağ'), (N'Pursaklar'),
(N'Gölbaşı'), (N'Polatlı'), (N'Çubuk'), (N'Beypazarı'),
(N'Kahramankazan'), (N'Akyurt'), (N'Elmadağ'), (N'Haymana'),
(N'Şereflikoçhisar'), (N'Bala'), (N'Kızılcahamam'), (N'Nallıhan'),
(N'Ayaş'), (N'Güdül'), (N'Çamlıdere'), (N'Kalecik'), (N'Evren');
GO

-- Mülk Tipleri
INSERT INTO MulkTipleri (TipAdi) VALUES
(N'Daire'), (N'Müstakil Ev'), (N'Arsa'), (N'İş Yeri');
GO

-- Kullanıcılar (Şifre: admin123 - SHA256 hash)
INSERT INTO Kullanicilar (Ad, Soyad, Email, Sifre, Telefon, Rol, KayitTarihi) VALUES
(N'Admin', N'Yönetici', N'admin@emlak.com', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', '05001112233', 'Admin', '2025-01-01'),
(N'Ahmet', N'Yılmaz', N'ahmet@email.com', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', '05321112233', 'Normal', '2025-02-01');
GO

-- Örnek İlanlar
INSERT INTO Ilanlar (KullaniciID, MulkTipID, IlceID, Baslik, Aciklama, Fiyat, IlanTipiEnum, OdaSayisi, Metrekare, BinaYasi, KatNo, Esyali, Durum, OlusturmaTarihi) VALUES
(1, 1, 1, N'Çankaya''da 3+1 Satılık Daire', N'Merkezi konumda, metroya yakın, bakımlı 3+1 daire.', 3500000.00, 'Satilik', 3, 120, 8, 4, 0, 'Aktif', '2025-03-01'),
(1, 1, 4, N'Yenimahalle''de Kiralık 2+1 Daire', N'Site içinde, eşyalı, güvenlikli kiralık daire.', 15000.00, 'Kiralik', 2, 85, 3, 6, 1, 'Aktif', '2025-04-01'),
(2, 3, 5, N'Etimesgut''ta İmarlı Satılık Arsa', N'300 m² konut imarlı arsa. Ana yola cepheli.', 1800000.00, 'Satilik', 0, 300, 0, 0, 0, 'Aktif', '2025-05-01'),
(2, 4, 1, N'Çankaya Kızılay''da Kiralık Ofis', N'Merkezi konumda, 100 m² kullanışlı ofis.', 25000.00, 'Kiralik', 0, 100, 5, 3, 1, 'Aktif', '2025-05-15');
GO

PRINT 'Örnek veriler başarıyla eklendi.';
GO
