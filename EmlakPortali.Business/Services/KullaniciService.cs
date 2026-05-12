using System.Security.Cryptography;
using System.Text;
using EmlakPortali.Core.Entities;
using EmlakPortali.Core.Enums;
using EmlakPortali.Core.Interfaces;

namespace EmlakPortali.Business.Services
{
    public class KullaniciService
    {
        private readonly IKullaniciRepository _kullaniciRepo;

        public KullaniciService(IKullaniciRepository kullaniciRepo)
        {
            _kullaniciRepo = kullaniciRepo;
        }

        /// <summary>
        /// Kullanıcı girişi - email ve şifre doğrulama
        /// </summary>
        public Kullanici? GirisYap(string email, string sifre)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(sifre))
                return null;

            string sifreHash = SifreHashle(sifre);
            return _kullaniciRepo.GirisYap(email.Trim().ToLower(), sifreHash);
        }

        /// <summary>
        /// Yeni kullanıcı kaydı
        /// </summary>
        public (bool basarili, string mesaj) KayitOl(string ad, string soyad, string email, string sifre, string? telefon)
        {
            // Validasyonlar
            if (string.IsNullOrWhiteSpace(ad))
                return (false, "Ad alanı boş bırakılamaz.");

            if (string.IsNullOrWhiteSpace(soyad))
                return (false, "Soyad alanı boş bırakılamaz.");

            if (string.IsNullOrWhiteSpace(email))
                return (false, "E-posta alanı boş bırakılamaz.");

            if (!email.Contains("@") || !email.Contains("."))
                return (false, "Geçerli bir e-posta adresi giriniz.");

            if (string.IsNullOrWhiteSpace(sifre))
                return (false, "Şifre alanı boş bırakılamaz.");

            if (sifre.Length < 6)
                return (false, "Şifre en az 6 karakter olmalıdır.");

            // Email kontrolü
            if (_kullaniciRepo.EmailVarMi(email.Trim().ToLower()))
                return (false, "Bu e-posta adresi zaten kayıtlı.");

            var kullanici = new Kullanici
            {
                Ad = ad.Trim(),
                Soyad = soyad.Trim(),
                Email = email.Trim().ToLower(),
                Sifre = SifreHashle(sifre),
                Telefon = telefon?.Trim(),
                Rol = KullaniciRol.Normal,
                KayitTarihi = DateTime.Now
            };

            _kullaniciRepo.Ekle(kullanici);
            return (true, "Kayıt başarıyla tamamlandı.");
        }

        /// <summary>
        /// Kullanıcı profil güncelleme
        /// </summary>
        public (bool basarili, string mesaj) ProfilGuncelle(int kullaniciId, string ad, string soyad, string? telefon, string? yeniSifre)
        {
            var kullanici = _kullaniciRepo.GetirById(kullaniciId);
            if (kullanici == null)
                return (false, "Kullanıcı bulunamadı.");

            if (string.IsNullOrWhiteSpace(ad))
                return (false, "Ad alanı boş bırakılamaz.");

            if (string.IsNullOrWhiteSpace(soyad))
                return (false, "Soyad alanı boş bırakılamaz.");

            kullanici.Ad = ad.Trim();
            kullanici.Soyad = soyad.Trim();
            kullanici.Telefon = telefon?.Trim();

            if (!string.IsNullOrWhiteSpace(yeniSifre))
            {
                if (yeniSifre.Length < 6)
                    return (false, "Şifre en az 6 karakter olmalıdır.");

                kullanici.Sifre = SifreHashle(yeniSifre);
            }

            _kullaniciRepo.Guncelle(kullanici);
            return (true, "Profil başarıyla güncellendi.");
        }

        /// <summary>
        /// Tüm kullanıcıları getir (Admin için)
        /// </summary>
        public List<Kullanici> TumKullanicilariGetir()
        {
            return _kullaniciRepo.TumunuGetir();
        }

        /// <summary>
        /// SHA256 ile şifre hashleme
        /// </summary>
        public static string SifreHashle(string sifre)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(sifre));
            return BitConverter.ToString(bytes).Replace("-", "").ToLower();
        }
    }
}
