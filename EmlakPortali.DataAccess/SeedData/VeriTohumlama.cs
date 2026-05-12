using Microsoft.EntityFrameworkCore;
using EmlakPortali.Core.Entities;
using EmlakPortali.Core.Enums;

namespace EmlakPortali.DataAccess.SeedData
{
    public static class VeriTohumlama
    {
        public static void Tohumla(ModelBuilder modelBuilder)
        {
            // Mülk Tipleri
            modelBuilder.Entity<MulkTip>().HasData(
                new MulkTip { MulkTipID = 1, TipAdi = "Daire" },
                new MulkTip { MulkTipID = 2, TipAdi = "Müstakil Ev" },
                new MulkTip { MulkTipID = 3, TipAdi = "Arsa" },
                new MulkTip { MulkTipID = 4, TipAdi = "İş Yeri" }
            );

            // Ankara İlçeleri
            modelBuilder.Entity<Ilce>().HasData(
                new Ilce { IlceID = 1, IlceAdi = "Çankaya" },
                new Ilce { IlceID = 2, IlceAdi = "Keçiören" },
                new Ilce { IlceID = 3, IlceAdi = "Mamak" },
                new Ilce { IlceID = 4, IlceAdi = "Yenimahalle" },
                new Ilce { IlceID = 5, IlceAdi = "Etimesgut" },
                new Ilce { IlceID = 6, IlceAdi = "Sincan" },
                new Ilce { IlceID = 7, IlceAdi = "Altındağ" },
                new Ilce { IlceID = 8, IlceAdi = "Pursaklar" },
                new Ilce { IlceID = 9, IlceAdi = "Gölbaşı" },
                new Ilce { IlceID = 10, IlceAdi = "Polatlı" },
                new Ilce { IlceID = 11, IlceAdi = "Çubuk" },
                new Ilce { IlceID = 12, IlceAdi = "Beypazarı" },
                new Ilce { IlceID = 13, IlceAdi = "Kahramankazan" },
                new Ilce { IlceID = 14, IlceAdi = "Akyurt" },
                new Ilce { IlceID = 15, IlceAdi = "Elmadağ" },
                new Ilce { IlceID = 16, IlceAdi = "Haymana" },
                new Ilce { IlceID = 17, IlceAdi = "Şereflikoçhisar" },
                new Ilce { IlceID = 18, IlceAdi = "Bala" },
                new Ilce { IlceID = 19, IlceAdi = "Kızılcahamam" },
                new Ilce { IlceID = 20, IlceAdi = "Nallıhan" },
                new Ilce { IlceID = 21, IlceAdi = "Ayaş" },
                new Ilce { IlceID = 22, IlceAdi = "Güdül" },
                new Ilce { IlceID = 23, IlceAdi = "Çamlıdere" },
                new Ilce { IlceID = 24, IlceAdi = "Kalecik" },
                new Ilce { IlceID = 25, IlceAdi = "Evren" }
            );

            // Admin kullanıcı (şifre: admin123)
            modelBuilder.Entity<Kullanici>().HasData(
                new Kullanici
                {
                    KullaniciID = 1,
                    Ad = "Admin",
                    Soyad = "Yönetici",
                    Email = "admin@emlak.com",
                    Sifre = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9",
                    Telefon = "05001112233",
                    Rol = KullaniciRol.Admin,
                    KayitTarihi = new DateTime(2025, 1, 1)
                },
                new Kullanici
                {
                    KullaniciID = 2,
                    Ad = "Ahmet",
                    Soyad = "Yılmaz",
                    Email = "ahmet@email.com",
                    Sifre = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9",
                    Telefon = "05321112233",
                    Rol = KullaniciRol.Normal,
                    KayitTarihi = new DateTime(2025, 2, 1)
                }
            );

            // Örnek ilanlar
            modelBuilder.Entity<Ilan>().HasData(
                new Ilan
                {
                    IlanID = 1, KullaniciID = 1, MulkTipID = 1, IlceID = 1,
                    Baslik = "Çankaya'da 3+1 Satılık Daire",
                    Aciklama = "Merkezi konumda, metroya yakın, bakımlı 3+1 daire.",
                    Fiyat = 3500000m, IlanTipiEnum = IlanTipi.Satilik,
                    OdaSayisi = 3, Metrekare = 120, BinaYasi = 8, KatNo = 4,
                    Esyali = false, Durum = IlanDurum.Aktif,
                    OlusturmaTarihi = new DateTime(2025, 3, 1)
                },
                new Ilan
                {
                    IlanID = 2, KullaniciID = 1, MulkTipID = 1, IlceID = 4,
                    Baslik = "Yenimahalle'de Kiralık 2+1 Daire",
                    Aciklama = "Site içinde, eşyalı, güvenlikli kiralık daire.",
                    Fiyat = 15000m, IlanTipiEnum = IlanTipi.Kiralik,
                    OdaSayisi = 2, Metrekare = 85, BinaYasi = 3, KatNo = 6,
                    Esyali = true, Durum = IlanDurum.Aktif,
                    OlusturmaTarihi = new DateTime(2025, 4, 1)
                },
                new Ilan
                {
                    IlanID = 3, KullaniciID = 2, MulkTipID = 3, IlceID = 5,
                    Baslik = "Etimesgut'ta İmarlı Satılık Arsa",
                    Aciklama = "300 m² konut imarlı arsa. Ana yola cepheli.",
                    Fiyat = 1800000m, IlanTipiEnum = IlanTipi.Satilik,
                    OdaSayisi = 0, Metrekare = 300, BinaYasi = 0, KatNo = 0,
                    Esyali = false, Durum = IlanDurum.Aktif,
                    OlusturmaTarihi = new DateTime(2025, 5, 1)
                },
                new Ilan
                {
                    IlanID = 4, KullaniciID = 2, MulkTipID = 4, IlceID = 1,
                    Baslik = "Çankaya Kızılay'da Kiralık Ofis",
                    Aciklama = "Merkezi konumda, 100 m² kullanışlı ofis.",
                    Fiyat = 25000m, IlanTipiEnum = IlanTipi.Kiralik,
                    OdaSayisi = 0, Metrekare = 100, BinaYasi = 5, KatNo = 3,
                    Esyali = true, Durum = IlanDurum.Aktif,
                    OlusturmaTarihi = new DateTime(2025, 5, 15)
                }
            );
        }
    }
}
