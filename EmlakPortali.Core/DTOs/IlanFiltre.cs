using EmlakPortali.Core.Enums;

namespace EmlakPortali.Core.DTOs
{
    public class IlanFiltre
    {
        public int? IlceID { get; set; }
        public int? MulkTipID { get; set; }
        public IlanTipi? IlanTipi { get; set; }
        public decimal? MinFiyat { get; set; }
        public decimal? MaxFiyat { get; set; }
        public int? MinOdaSayisi { get; set; }
        public string? AramaMetni { get; set; }
    }
}
