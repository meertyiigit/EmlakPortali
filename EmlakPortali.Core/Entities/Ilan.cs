using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EmlakPortali.Core.Enums;

namespace EmlakPortali.Core.Entities
{
    [Table("Ilanlar")]
    public class Ilan
    {
        [Key]
        public int IlanID { get; set; }

        [Required]
        public int KullaniciID { get; set; }

        [Required]
        public int MulkTipID { get; set; }

        [Required]
        public int IlceID { get; set; }

        [Required]
        [MaxLength(200)]
        public string Baslik { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Aciklama { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Fiyat { get; set; }

        [Required]
        public IlanTipi IlanTipiEnum { get; set; }

        public int OdaSayisi { get; set; }
        public int Metrekare { get; set; }
        public int BinaYasi { get; set; }
        public int KatNo { get; set; }
        public bool Esyali { get; set; }

        [Required]
        public IlanDurum Durum { get; set; } = IlanDurum.Aktif;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        [ForeignKey("KullaniciID")]
        public virtual Kullanici Kullanici { get; set; } = null!;

        [ForeignKey("MulkTipID")]
        public virtual MulkTip MulkTip { get; set; } = null!;

        [ForeignKey("IlceID")]
        public virtual Ilce Ilce { get; set; } = null!;

        public virtual ICollection<Favori> Favoriler { get; set; } = new List<Favori>();
    }
}
