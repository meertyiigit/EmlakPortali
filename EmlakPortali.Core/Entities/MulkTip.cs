using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmlakPortali.Core.Entities
{
    [Table("MulkTipleri")]
    public class MulkTip
    {
        [Key]
        public int MulkTipID { get; set; }

        [Required]
        [MaxLength(50)]
        public string TipAdi { get; set; } = string.Empty;

        // Navigation Properties
        public virtual ICollection<Ilan> Ilanlar { get; set; } = new List<Ilan>();
    }
}
