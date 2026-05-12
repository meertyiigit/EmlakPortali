using EmlakPortali.Core.Entities;

namespace EmlakPortali.Core.Interfaces
{
    public interface IFavoriRepository
    {
        List<Favori> KullaniciFavorileri(int kullaniciId);
        void Ekle(Favori favori);
        void Sil(int favoriId);
        void SilByKullaniciVeIlan(int kullaniciId, int ilanId);
        bool FavoriMi(int kullaniciId, int ilanId);
    }
}
