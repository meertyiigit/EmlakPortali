using EmlakPortali.Core.Entities;

namespace EmlakPortali.UI.Helpers
{
    /// <summary>
    /// Oturum açmış kullanıcı bilgilerini tutan static sınıf
    /// </summary>
    public static class OturumYoneticisi
    {
        public static Kullanici? AktifKullanici { get; set; }

        public static bool GirisYapildiMi => AktifKullanici != null;

        public static bool AdminMi => AktifKullanici?.Rol == Core.Enums.KullaniciRol.Admin;

        public static void CikisYap()
        {
            AktifKullanici = null;
        }
    }
}
