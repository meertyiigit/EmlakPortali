using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmlakPortali.Core.Entities
{
    [Table("Favoriler")]
    public class Favori
    {
        [Key]
        public int FavoriID { get; set; }

        [Required]
        public int KullaniciID { get; set; }

        [Required]
        public int IlanID { get; set; }

        public DateTime EklenmeTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("KullaniciID")]
        public virtual Kullanici Kullanici { get; set; } = null!;

        [ForeignKey("IlanID")]
        public virtual Ilan Ilan { get; set; } = null!;
    }
}
