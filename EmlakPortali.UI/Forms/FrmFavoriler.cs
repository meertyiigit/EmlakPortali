using EmlakPortali.Business.Services;
using EmlakPortali.DataAccess.Context;
using EmlakPortali.DataAccess.Repositories;
using EmlakPortali.UI.Helpers;

namespace EmlakPortali.UI.Forms
{
    public class FrmFavoriler : Form
    {
        private DataGridView dgvFavoriler;

        public FrmFavoriler()
        {
            this.Text = "Favorilerim";
            this.Size = new Size(800, 450);
            this.BackColor = UITheme.BackgroundColor;

            this.Controls.Add(new Label { Text = "Favori İlanlarım", Font = UITheme.SubHeaderFont, Location = new Point(10, 10), AutoSize = true });

            var pnlBtn = new Panel { Dock = DockStyle.Bottom, Height = 40, BackColor = Color.White };
            var btnDetay = new Button { Text = "Detay", Size = new Size(100, 30), Location = new Point(8, 5) };
            UITheme.StilUygulaButon(btnDetay, UITheme.PrimaryColor);
            btnDetay.Click += (s, e) => DetayAc();
            pnlBtn.Controls.Add(btnDetay);

            var btnCikar = new Button { Text = "Favoriden Çıkar", Size = new Size(130, 30), Location = new Point(115, 5) };
            UITheme.StilUygulaButon(btnCikar, UITheme.DangerColor);
            btnCikar.Click += (s, e) => FavoriCikar();
            pnlBtn.Controls.Add(btnCikar);

            dgvFavoriler = new DataGridView { Location = new Point(10, 40), Size = new Size(760, 310), Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom };
            UITheme.StilUygulaDataGridView(dgvFavoriler);

            this.Controls.Add(dgvFavoriler);
            this.Controls.Add(pnlBtn);

            Yukle();
        }

        private List<Core.Entities.Favori> _favoriler = new();

        private void Yukle()
        {
            if (OturumYoneticisi.AktifKullanici == null) return;
            try
            {
                using var ctx = new EmlakDbContext();
                var svc = new FavoriService(new FavoriRepository(ctx));
                _favoriler = svc.KullaniciFavorileriGetir(OturumYoneticisi.AktifKullanici.KullaniciID);

                dgvFavoriler.Rows.Clear(); dgvFavoriler.Columns.Clear();
                dgvFavoriler.Columns.AddRange(new[] {
                    new DataGridViewTextBoxColumn { Name = "Baslik", HeaderText = "Başlık", Width = 250 },
                    new DataGridViewTextBoxColumn { Name = "Ilce", HeaderText = "İlçe" },
                    new DataGridViewTextBoxColumn { Name = "Tip", HeaderText = "Tür" },
                    new DataGridViewTextBoxColumn { Name = "Fiyat", HeaderText = "Fiyat" },
                    new DataGridViewTextBoxColumn { Name = "Tarih", HeaderText = "Eklenme Tarihi" }
                });
                foreach (var f in _favoriler)
                    dgvFavoriler.Rows.Add(f.Ilan?.Baslik, f.Ilan?.Ilce?.IlceAdi, f.Ilan?.MulkTip?.TipAdi,
                        f.Ilan?.Fiyat.ToString("N0") + " ₺", f.EklenmeTarihi.ToString("dd.MM.yyyy"));
            }
            catch (Exception ex) { MessageBox.Show($"Hata: {ex.Message}"); }
        }

        private void DetayAc()
        {
            if (dgvFavoriler.SelectedRows.Count > 0)
            {
                int idx = dgvFavoriler.SelectedRows[0].Index;
                if (idx >= 0 && idx < _favoriler.Count)
                    new FrmIlanDetay(_favoriler[idx].IlanID).ShowDialog();
            }
        }

        private void FavoriCikar()
        {
            if (dgvFavoriler.SelectedRows.Count == 0 || OturumYoneticisi.AktifKullanici == null) return;
            int idx = dgvFavoriler.SelectedRows[0].Index;
            if (idx < 0 || idx >= _favoriler.Count) return;
            try
            {
                using var ctx = new EmlakDbContext();
                var svc = new FavoriService(new FavoriRepository(ctx));
                svc.FavoridenCikar(OturumYoneticisi.AktifKullanici.KullaniciID, _favoriler[idx].IlanID);
                Yukle();
            }
            catch (Exception ex) { MessageBox.Show($"Hata: {ex.Message}"); }
        }
    }
}
