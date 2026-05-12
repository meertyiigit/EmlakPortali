using EmlakPortali.Business.Services;
using EmlakPortali.DataAccess.Context;
using EmlakPortali.DataAccess.Repositories;
using EmlakPortali.UI.Helpers;

namespace EmlakPortali.UI.Forms
{
    public class FrmGiris : Form
    {
        private TextBox txtEmail, txtSifre;
        private Button btnGiris, btnKayitOl;
        private Label lblHata;

        public FrmGiris()
        {
            this.Text = "Emlak Portalı - Giriş";
            this.Size = new Size(380, 340);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            var lblBaslik = new Label
            {
                Text = "Emlak Portalı",
                Font = UITheme.HeaderFont,
                ForeColor = UITheme.PrimaryColor,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 50
            };
            this.Controls.Add(lblBaslik);

            int x = 40, y = 65, w = 280;

            this.Controls.Add(new Label { Text = "E-posta", Font = UITheme.NormalFont, Location = new Point(x, y), AutoSize = true });
            txtEmail = new TextBox { Location = new Point(x, y + 22), Size = new Size(w, 28), Font = UITheme.NormalFont, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(txtEmail);

            y += 55;
            this.Controls.Add(new Label { Text = "Şifre", Font = UITheme.NormalFont, Location = new Point(x, y), AutoSize = true });
            txtSifre = new TextBox { Location = new Point(x, y + 22), Size = new Size(w, 28), Font = UITheme.NormalFont, BorderStyle = BorderStyle.FixedSingle, UseSystemPasswordChar = true };
            this.Controls.Add(txtSifre);

            y += 55;
            lblHata = new Label { Text = "", Font = UITheme.SmallFont, ForeColor = UITheme.DangerColor, Location = new Point(x, y), Size = new Size(w, 18), Visible = false };
            this.Controls.Add(lblHata);

            y += 22;
            btnGiris = new Button { Text = "Giriş Yap", Location = new Point(x, y), Size = new Size(w, 35) };
            UITheme.StilUygulaButon(btnGiris, UITheme.PrimaryColor);
            btnGiris.Click += BtnGiris_Click;
            this.Controls.Add(btnGiris);

            y += 42;
            btnKayitOl = new Button { Text = "Kayıt Ol", Location = new Point(x, y), Size = new Size(w, 30), FlatStyle = FlatStyle.Flat, BackColor = Color.White, ForeColor = UITheme.PrimaryColor, Font = UITheme.NormalFont };
            btnKayitOl.FlatAppearance.BorderColor = UITheme.PrimaryColor;
            btnKayitOl.Click += (s, e) => new FrmKayit().ShowDialog();
            this.Controls.Add(btnKayitOl);

            this.AcceptButton = btnGiris;
        }

        private void BtnGiris_Click(object? sender, EventArgs e)
        {
            lblHata.Visible = false;
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                lblHata.Text = "E-posta ve şifre boş bırakılamaz.";
                lblHata.Visible = true;
                return;
            }

            try
            {
                using var ctx = new EmlakDbContext();
                var svc = new KullaniciService(new KullaniciRepository(ctx));
                var kullanici = svc.GirisYap(txtEmail.Text.Trim(), txtSifre.Text);
                if (kullanici != null)
                {
                    OturumYoneticisi.AktifKullanici = kullanici;
                    new FrmAnaSayfa().Show();
                    this.Hide();
                }
                else
                {
                    lblHata.Text = "E-posta veya şifre hatalı!";
                    lblHata.Visible = true;
                    txtSifre.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veritabanı bağlantı hatası:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
