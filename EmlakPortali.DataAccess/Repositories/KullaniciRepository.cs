using Microsoft.EntityFrameworkCore;
using EmlakPortali.Core.Entities;
using EmlakPortali.Core.Interfaces;
using EmlakPortali.DataAccess.Context;

namespace EmlakPortali.DataAccess.Repositories
{
    public class KullaniciRepository : IKullaniciRepository
    {
        private readonly EmlakDbContext _context;

        public KullaniciRepository(EmlakDbContext context)
        {
            _context = context;
        }

        public Kullanici? GirisYap(string email, string sifreHash)
        {
            return _context.Kullanicilar
                .FirstOrDefault(k => k.Email == email && k.Sifre == sifreHash);
        }

        public Kullanici? EmailIleGetir(string email)
        {
            return _context.Kullanicilar
                .FirstOrDefault(k => k.Email == email);
        }

        public Kullanici? GetirById(int kullaniciId)
        {
            return _context.Kullanicilar.Find(kullaniciId);
        }

        public void Ekle(Kullanici kullanici)
        {
            _context.Kullanicilar.Add(kullanici);
            _context.SaveChanges();
        }

        public void Guncelle(Kullanici kullanici)
        {
            _context.Kullanicilar.Update(kullanici);
            _context.SaveChanges();
        }

        public List<Kullanici> TumunuGetir()
        {
            return _context.Kullanicilar.ToList();
        }

        public void Sil(int kullaniciId)
        {
            var kullanici = _context.Kullanicilar.Find(kullaniciId);
            if (kullanici != null)
            {
                _context.Kullanicilar.Remove(kullanici);
                _context.SaveChanges();
            }
        }

        public bool EmailVarMi(string email)
        {
            return _context.Kullanicilar.Any(k => k.Email == email);
        }
    }
}
