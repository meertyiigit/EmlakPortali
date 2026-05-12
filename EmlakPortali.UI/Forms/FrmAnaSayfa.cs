using EmlakPortali.Business.Services;
using EmlakPortali.DataAccess.Context;
using EmlakPortali.DataAccess.Repositories;
using EmlakPortali.UI.Helpers;

namespace EmlakPortali.UI.Forms
{
    public class FrmAnaSayfa : Form
    {
        private Panel pnlSidebar, pnlContent;

        public FrmAnaSayfa()
        {
            this.Text = "Emlak Portalı";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = UITheme.BackgroundColor;
            this.FormClosed += (s, e) => Application.Exit();

            // Sidebar
            pnlSidebar = new Panel { Dock = DockStyle.Left, Width = 180, BackColor = UITheme.SidebarColor };
            var lblLogo = new Label
            {
                Text = "Emlak Portalı",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 45,
                BackColor = UITheme.PrimaryDark
            };
            pnlSidebar.Controls.Add(lblLogo);

            int y = 55;
            AddMenuBtn("Ana Sayfa", y, (s, e) => DashboardYukle()); y += 35;
            AddMenuBtn("Tüm İlanlar", y, (s, e) => GosterForm(new FrmIlanListesi())); y += 35;
            AddMenuBtn("İlan Ekle", y, (s, e) => new FrmIlanEkle().ShowDialog()); y += 35;
            AddMenuBtn("İlanlarım", y, (s, e) => GosterForm(new FrmIlanListesi(true))); y += 35;
            AddMenuBtn("Favorilerim", y, (s, e) => GosterForm(new FrmFavoriler())); y += 35;
            AddMenuBtn("Profilim", y, (s, e) => new FrmProfil().ShowDialog()); y += 35;

            if (OturumYoneticisi.AdminMi)
            {
                y += 10;
                pnlSidebar.Controls.Add(new Label { Text = "— Yönetim —", Font = UITheme.SmallFont, ForeColor = UITheme.AccentColor, TextAlign = ContentAlignment.MiddleCenter, Location = new Point(0, y), Size = new Size(180, 18) });
                y += 22;
                AddMenuBtn("Kullanıcılar", y, (s, e) => KullaniciYonetimi());
            }

            var btnCikis = new Button
            {
                Text = "Çıkış",
                Font = UITheme.ButtonFont,
                ForeColor = Color.White,
                BackColor = UITheme.DangerColor,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(160, 30),
                Location = new Point(10, 480),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                Cursor = Cursors.Hand
            };
            btnCikis.FlatAppearance.BorderSize = 0;
            btnCikis.Click += (s, e) =>
            {
                if (MessageBox.Show("Çıkış yapmak istiyor musunuz?", "Çıkış", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    OturumYoneticisi.CikisYap();
                    new FrmGiris().Show();
                    this.Close();
                }
            };
            pnlSidebar.Controls.Add(btnCikis);

            // Üst bilgi
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 35, BackColor = Color.White };
            var kullanici = OturumYoneticisi.AktifKullanici;
            string rolText = OturumYoneticisi.AdminMi ? "Yönetici" : "Kullanıcı";
            pnlHeader.Controls.Add(new Label
            {
                Text = $"Hoş geldiniz, {kullanici?.Ad} {kullanici?.Soyad}  ({rolText})",
                Font = UITheme.NormalFont,
                ForeColor = UITheme.TextPrimary,
                AutoSize = true,
                Location = new Point(10, 8)
            });

            // İçerik
            pnlContent = new Panel { Dock = DockStyle.Fill, BackColor = UITheme.BackgroundColor, Padding = new Padding(8), AutoScroll = true };

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlSidebar);

            DashboardYukle();
        }

        private void AddMenuBtn(string text, int y, EventHandler click)
        {
            var btn = new Button
            {
                Text = "  " + text,
                Font = UITheme.NormalFont,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Size = new Size(180, 32),
                Location = new Point(0, y),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(80, 80, 80);
            btn.Click += click;
            pnlSidebar.Controls.Add(btn);
        }

        private void DashboardYukle()
        {
            pnlContent.Controls.Clear();
            try
            {
                using var ctx = new EmlakDbContext();
                var svc = new IlanService(new IlanRepository(ctx));
                int toplam = svc.ToplamAktifIlanSayisi();
                var son = svc.SonEklenenIlanlar(5);

                pnlContent.Controls.Add(new Label { Text = "Özet", Font = UITheme.SubHeaderFont, ForeColor = UITheme.TextPrimary, Location = new Point(5, 5), AutoSize = true });

                // Bilgi kutuları
                AddStatCard("Aktif İlan", toplam.ToString(), UITheme.PrimaryColor, 5, 40);
                AddStatCard("Hesap Türü", OturumYoneticisi.AdminMi ? "Yönetici" : "Kullanıcı", UITheme.SecondaryColor, 180, 40);

                pnlContent.Controls.Add(new Label { Text = "Son Eklenen İlanlar", Font = UITheme.SubHeaderFont, ForeColor = UITheme.TextPrimary, Location = new Point(5, 140), AutoSize = true });

                var dgv = new DataGridView { Location = new Point(5, 170), Size = new Size(760, 280), Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top };
                UITheme.StilUygulaDataGridView(dgv);
                dgv.Columns.AddRange(new[]
                {
                    new DataGridViewTextBoxColumn { Name = "Baslik", HeaderText = "Başlık" },
                    new DataGridViewTextBoxColumn { Name = "Ilce", HeaderText = "İlçe" },
                    new DataGridViewTextBoxColumn { Name = "Tip", HeaderText = "Tür" },
                    new DataGridViewTextBoxColumn { Name = "Fiyat", HeaderText = "Fiyat" },
                    new DataGridViewTextBoxColumn { Name = "Durum", HeaderText = "Durum" }
                });
                foreach (var i in son)
                    dgv.Rows.Add(i.Baslik, i.Ilce?.IlceAdi, i.MulkTip?.TipAdi, i.Fiyat.ToString("N0") + " ₺", i.Durum.ToString());
                dgv.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0 && e.RowIndex < son.Count) new FrmIlanDetay(son[e.RowIndex].IlanID).ShowDialog(); };
                pnlContent.Controls.Add(dgv);
            }
            catch (Exception ex) { MessageBox.Show($"Hata: {ex.Message}"); }
        }

        private void AddStatCard(string title, string value, Color color, int x, int y)
        {
            var p = new Panel { Location = new Point(x, y), Size = new Size(165, 85), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            p.Controls.Add(new Label { Text = title, Font = UITheme.SmallFont, ForeColor = UITheme.TextSecondary, Location = new Point(10, 10), AutoSize = true });
            p.Controls.Add(new Label { Text = value, Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = color, Location = new Point(10, 35), AutoSize = true });
            pnlContent.Controls.Add(p);
        }

        private void GosterForm(Form form)
        {
            pnlContent.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(form);
            form.Show();
        }

        private void KullaniciYonetimi()
        {
            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(new Label { Text = "Kullanıcı Yönetimi", Font = UITheme.SubHeaderFont, Location = new Point(5, 5), AutoSize = true });
            try
            {
                using var ctx = new EmlakDbContext();
                var svc = new KullaniciService(new KullaniciRepository(ctx));
                var liste = svc.TumKullanicilariGetir();
                var dgv = new DataGridView { Location = new Point(5, 35), Size = new Size(760, 400), Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom };
                UITheme.StilUygulaDataGridView(dgv);
                dgv.Columns.AddRange(new[]
                {
                    new DataGridViewTextBoxColumn { Name = "ID", HeaderText = "ID" },
                    new DataGridViewTextBoxColumn { Name = "Ad", HeaderText = "Ad Soyad" },
                    new DataGridViewTextBoxColumn { Name = "Email", HeaderText = "E-posta" },
                    new DataGridViewTextBoxColumn { Name = "Rol", HeaderText = "Rol" },
                    new DataGridViewTextBoxColumn { Name = "Tarih", HeaderText = "Kayıt Tarihi" }
                });
                foreach (var k in liste) dgv.Rows.Add(k.KullaniciID, $"{k.Ad} {k.Soyad}", k.Email, k.Rol.ToString(), k.KayitTarihi.ToString("dd.MM.yyyy"));
                pnlContent.Controls.Add(dgv);
            }
            catch (Exception ex) { MessageBox.Show($"Hata: {ex.Message}"); }
        }
    }
}
