using EmlakPortali.Core.Entities;

namespace EmlakPortali.Core.Interfaces
{
    public interface ISehirIlceRepository
    {
        List<Ilce> TumIlceler();
        List<MulkTip> TumMulkTipleri();
    }
}
