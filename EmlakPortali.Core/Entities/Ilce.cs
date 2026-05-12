using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmlakPortali.Core.Entities
{
    [Table("Ilceler")]
    public class Ilce
    {
        [Key]
        public int IlceID { get; set; }

        [Required]
        [MaxLength(50)]
        public string IlceAdi { get; set; } = string.Empty;

        public virtual ICollection<Ilan> Ilanlar { get; set; } = new List<Ilan>();
    }
}
