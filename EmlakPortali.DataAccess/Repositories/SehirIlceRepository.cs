using EmlakPortali.Core.Entities;
using EmlakPortali.Core.Interfaces;
using EmlakPortali.DataAccess.Context;

namespace EmlakPortali.DataAccess.Repositories
{
    public class SehirIlceRepository : ISehirIlceRepository
    {
        private readonly EmlakDbContext _context;

        public SehirIlceRepository(EmlakDbContext context)
        {
            _context = context;
        }

        public List<Ilce> TumIlceler()
        {
            return _context.Ilceler.OrderBy(il => il.IlceAdi).ToList();
        }

        public List<MulkTip> TumMulkTipleri()
        {
            return _context.MulkTipleri.OrderBy(m => m.TipAdi).ToList();
        }
    }
}
