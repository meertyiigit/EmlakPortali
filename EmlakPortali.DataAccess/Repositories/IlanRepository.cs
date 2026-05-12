using Microsoft.EntityFrameworkCore;
using EmlakPortali.Core.DTOs;
using EmlakPortali.Core.Entities;
using EmlakPortali.Core.Enums;
using EmlakPortali.Core.Interfaces;
using EmlakPortali.DataAccess.Context;

namespace EmlakPortali.DataAccess.Repositories
{
    public class IlanRepository : IIlanRepository
    {
        private readonly EmlakDbContext _context;

        public IlanRepository(EmlakDbContext context)
        {
            _context = context;
        }

        public List<Ilan> TumunuGetir()
        {
            return _context.Ilanlar
                .Include(i => i.Kullanici)
                .Include(i => i.MulkTip)
                .Include(i => i.Ilce)
                .OrderByDescending(i => i.OlusturmaTarihi)
                .ToList();
        }

        public List<Ilan> Filtrele(IlanFiltre filtre)
        {
            var query = _context.Ilanlar
                .Include(i => i.Kullanici)
                .Include(i => i.MulkTip)
                .Include(i => i.Ilce)
                .AsQueryable();

            if (filtre.IlceID.HasValue && filtre.IlceID > 0)
                query = query.Where(i => i.IlceID == filtre.IlceID);

            if (filtre.MulkTipID.HasValue && filtre.MulkTipID > 0)
                query = query.Where(i => i.MulkTipID == filtre.MulkTipID);

            if (filtre.IlanTipi.HasValue)
                query = query.Where(i => i.IlanTipiEnum == filtre.IlanTipi);

            if (filtre.MinFiyat.HasValue)
                query = query.Where(i => i.Fiyat >= filtre.MinFiyat);
            if (filtre.MaxFiyat.HasValue)
                query = query.Where(i => i.Fiyat <= filtre.MaxFiyat);

            if (filtre.MinOdaSayisi.HasValue)
                query = query.Where(i => i.OdaSayisi >= filtre.MinOdaSayisi);

            if (!string.IsNullOrWhiteSpace(filtre.AramaMetni))
            {
                var metin = filtre.AramaMetni.ToLower();
                query = query.Where(i => i.Baslik.ToLower().Contains(metin));
            }

            return query.OrderByDescending(i => i.OlusturmaTarihi).ToList();
        }

        public Ilan? GetirById(int ilanId)
        {
            return _context.Ilanlar
                .Include(i => i.Kullanici)
                .Include(i => i.MulkTip)
                .Include(i => i.Ilce)
                .FirstOrDefault(i => i.IlanID == ilanId);
        }

        public List<Ilan> KullanicininIlanlari(int kullaniciId)
        {
            return _context.Ilanlar
                .Include(i => i.MulkTip)
                .Include(i => i.Ilce)
                .Where(i => i.KullaniciID == kullaniciId)
                .OrderByDescending(i => i.OlusturmaTarihi)
                .ToList();
        }

        public void Ekle(Ilan ilan) { _context.Ilanlar.Add(ilan); _context.SaveChanges(); }

        public void Guncelle(Ilan ilan) { _context.Ilanlar.Update(ilan); _context.SaveChanges(); }

        public void Sil(int ilanId)
        {
            var ilan = _context.Ilanlar.Find(ilanId);
            if (ilan != null) { _context.Ilanlar.Remove(ilan); _context.SaveChanges(); }
        }

        public int ToplamIlanSayisi() => _context.Ilanlar.Count(i => i.Durum == IlanDurum.Aktif);

        public List<Ilan> SonEklenenler(int adet)
        {
            return _context.Ilanlar.Include(i => i.MulkTip).Include(i => i.Ilce)
                .Where(i => i.Durum == IlanDurum.Aktif)
                .OrderByDescending(i => i.OlusturmaTarihi).Take(adet).ToList();
        }
    }
}
