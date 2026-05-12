using Microsoft.EntityFrameworkCore;
using EmlakPortali.Core.Entities;

namespace EmlakPortali.DataAccess.Context
{
    public class EmlakDbContext : DbContext
    {
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Ilce> Ilceler { get; set; }
        public DbSet<MulkTip> MulkTipleri { get; set; }
        public DbSet<Ilan> Ilanlar { get; set; }
        public DbSet<Favori> Favoriler { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    @"Server=localhost;Database=EmlakPortaliDB;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Kullanici>().HasIndex(k => k.Email).IsUnique();

            modelBuilder.Entity<Ilan>().HasOne(i => i.Kullanici).WithMany(k => k.Ilanlar)
                .HasForeignKey(i => i.KullaniciID).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Ilan>().HasOne(i => i.MulkTip).WithMany(m => m.Ilanlar)
                .HasForeignKey(i => i.MulkTipID).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Ilan>().HasOne(i => i.Ilce).WithMany(il => il.Ilanlar)
                .HasForeignKey(i => i.IlceID).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Favori>().HasOne(f => f.Kullanici).WithMany(k => k.Favoriler)
                .HasForeignKey(f => f.KullaniciID).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Favori>().HasOne(f => f.Ilan).WithMany(i => i.Favoriler)
                .HasForeignKey(f => f.IlanID).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Favori>().HasIndex(f => new { f.KullaniciID, f.IlanID }).IsUnique();

            modelBuilder.Entity<Ilan>().Property(i => i.IlanTipiEnum).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<Ilan>().Property(i => i.Durum).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<Kullanici>().Property(k => k.Rol).HasConversion<string>().HasMaxLength(20);

            SeedData.VeriTohumlama.Tohumla(modelBuilder);
        }
    }
}
