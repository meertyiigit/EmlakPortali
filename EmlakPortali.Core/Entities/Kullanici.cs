using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EmlakPortali.Core.Enums;

namespace EmlakPortali.Core.Entities
{
    [Table("Kullanicilar")]
    public class Kullanici
    {
        [Key]
        public int KullaniciID { get; set; }

        [Required]
        [MaxLength(50)]
        public string Ad { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Soyad { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(256)]
        public string Sifre { get; set; } = string.Empty;

        [MaxLength(15)]
        public string? Telefon { get; set; }

        [Required]
        public KullaniciRol Rol { get; set; } = KullaniciRol.Normal;

        public DateTime KayitTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        public virtual ICollection<Ilan> Ilanlar { get; set; } = new List<Ilan>();
        public virtual ICollection<Favori> Favoriler { get; set; } = new List<Favori>();
    }
}
