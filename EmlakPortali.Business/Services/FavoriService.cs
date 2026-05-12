using EmlakPortali.Core.Entities;
using EmlakPortali.Core.Interfaces;

namespace EmlakPortali.Business.Services
{
    public class FavoriService
    {
        private readonly IFavoriRepository _favoriRepo;

        public FavoriService(IFavoriRepository favoriRepo)
        {
            _favoriRepo = favoriRepo;
        }

        /// <summary>
        /// Kullanıcının favorilerini getir
        /// </summary>
        public List<Favori> KullaniciFavorileriGetir(int kullaniciId)
        {
            return _favoriRepo.KullaniciFavorileri(kullaniciId);
        }

        /// <summary>
        /// Favoriye ekle
        /// </summary>
        public (bool basarili, string mesaj) FavoriyeEkle(int kullaniciId, int ilanId)
        {
            if (_favoriRepo.FavoriMi(kullaniciId, ilanId))
                return (false, "Bu ilan zaten favorilerinizde.");

            var favori = new Favori
            {
                KullaniciID = kullaniciId,
                IlanID = ilanId,
                EklenmeTarihi = DateTime.Now
            };

            _favoriRepo.Ekle(favori);
            return (true, "İlan favorilere eklendi.");
        }

        /// <summary>
        /// Favoriden çıkar
        /// </summary>
        public void FavoridenCikar(int kullaniciId, int ilanId)
        {
            _favoriRepo.SilByKullaniciVeIlan(kullaniciId, ilanId);
        }

        /// <summary>
        /// İlan favori mi kontrol et
        /// </summary>
        public bool FavoriMi(int kullaniciId, int ilanId)
        {
            return _favoriRepo.FavoriMi(kullaniciId, ilanId);
        }
    }
}
