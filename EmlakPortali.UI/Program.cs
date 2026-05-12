using EmlakPortali.DataAccess.Context;
using EmlakPortali.UI.Forms;

namespace EmlakPortali.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Veritabanını oluştur (yoksa)
            try
            {
                using var context = new EmlakDbContext();
                context.Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Veritabanına bağlanılamadı!\n\n{ex.Message}\n\nLütfen SQL Server'ın çalıştığından emin olun.",
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new FrmGiris());
        }
    }
}