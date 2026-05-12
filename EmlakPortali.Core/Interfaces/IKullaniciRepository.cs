using EmlakPortali.Core.Entities;

namespace EmlakPortali.Core.Interfaces
{
    public interface IKullaniciRepository
    {
        Kullanici? GirisYap(string email, string sifreHash);
        Kullanici? EmailIleGetir(string email);
        Kullanici? GetirById(int kullaniciId);
        void Ekle(Kullanici kullanici);
        void Guncelle(Kullanici kullanici);
        List<Kullanici> TumunuGetir();
        void Sil(int kullaniciId);
        bool EmailVarMi(string email);
    }
}
