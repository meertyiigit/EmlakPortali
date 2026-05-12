using Microsoft.EntityFrameworkCore;
using EmlakPortali.Core.Entities;
using EmlakPortali.Core.Interfaces;
using EmlakPortali.DataAccess.Context;

namespace EmlakPortali.DataAccess.Repositories
{
    public class FavoriRepository : IFavoriRepository
    {
        private readonly EmlakDbContext _context;
        public FavoriRepository(EmlakDbContext context) { _context = context; }

        public List<Favori> KullaniciFavorileri(int kullaniciId)
        {
            return _context.Favoriler
                .Include(f => f.Ilan).ThenInclude(i => i.MulkTip)
                .Include(f => f.Ilan).ThenInclude(i => i.Ilce)
                .Where(f => f.KullaniciID == kullaniciId)
                .OrderByDescending(f => f.EklenmeTarihi).ToList();
        }

        public void Ekle(Favori favori) { _context.Favoriler.Add(favori); _context.SaveChanges(); }

        public void Sil(int favoriId)
        {
            var f = _context.Favoriler.Find(favoriId);
            if (f != null) { _context.Favoriler.Remove(f); _context.SaveChanges(); }
        }

        public void SilByKullaniciVeIlan(int kullaniciId, int ilanId)
        {
            var f = _context.Favoriler.FirstOrDefault(x => x.KullaniciID == kullaniciId && x.IlanID == ilanId);
            if (f != null) { _context.Favoriler.Remove(f); _context.SaveChanges(); }
        }

        public bool FavoriMi(int kullaniciId, int ilanId)
        {
            return _context.Favoriler.Any(f => f.KullaniciID == kullaniciId && f.IlanID == ilanId);
        }
    }
}
