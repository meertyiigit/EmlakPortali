using EmlakPortali.Business.Services;
using EmlakPortali.DataAccess.Context;
using EmlakPortali.DataAccess.Repositories;
using EmlakPortali.UI.Helpers;

namespace EmlakPortali.UI.Forms
{
    public class FrmKayit : Form
    {
        private TextBox txtAd, txtSoyad, txtEmail, txtSifre, txtSifreTekrar, txtTelefon;
        private Label lblHata;

        public FrmKayit()
        {
            this.Text = "Kayıt Ol";
            this.Size = new Size(400, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.MinimizeBox = false;
            this.BackColor = Color.White;

            var lblBaslik = new Label
            {
                Text = "Yeni Hesap Oluştur",
                Font = UITheme.SubHeaderFont,
                ForeColor = UITheme.PrimaryColor,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 40
            };
            this.Controls.Add(lblBaslik);

            int x = 40, y = 50, w = 300;
            txtAd = AddField("Ad", x, ref y, w);
            txtSoyad = AddField("Soyad", x, ref y, w);
            txtEmail = AddField("E-posta", x, ref y, w);
            txtTelefon = AddField("Telefon", x, ref y, w);
            txtSifre = AddField("Şifre (en az 6 karakter)", x, ref y, w); txtSifre.UseSystemPasswordChar = true;
            txtSifreTekrar = AddField("Şifre Tekrar", x, ref y, w); txtSifreTekrar.UseSystemPasswordChar = true;

            lblHata = new Label { ForeColor = UITheme.DangerColor, Font = UITheme.SmallFont, Location = new Point(x, y), Size = new Size(w, 18), Visible = false };
            this.Controls.Add(lblHata); y += 22;

            var btnKayit = new Button { Text = "Kayıt Ol", Location = new Point(x, y), Size = new Size(140, 34) };
            UITheme.StilUygulaButon(btnKayit, UITheme.PrimaryColor);
            btnKayit.Click += BtnKayit_Click;
            this.Controls.Add(btnKayit);

            var btnIptal = new Button { Text = "İptal", Location = new Point(x + 160, y), Size = new Size(140, 34) };
            UITheme.StilUygulaButon(btnIptal, UITheme.TextSecondary);
            btnIptal.Click += (s, e) => this.Close();
            this.Controls.Add(btnIptal);
        }

        private TextBox AddField(string label, int x, ref int y, int w)
        {
            this.Controls.Add(new Label { Text = label, Font = UITheme.SmallFont, Location = new Point(x, y), AutoSize = true });
            var txt = new TextBox { Location = new Point(x, y + 18), Size = new Size(w, 26), Font = UITheme.NormalFont, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(txt); y += 48;
            return txt;
        }

        private void BtnKayit_Click(object? sender, EventArgs e)
        {
            lblHata.Visible = false;
            if (txtSifre.Text != txtSifreTekrar.Text) { lblHata.Text = "Şifreler eşleşmiyor!"; lblHata.Visible = true; return; }
            try
            {
                using var ctx = new EmlakDbContext();
                var svc = new KullaniciService(new KullaniciRepository(ctx));
                var (ok, msg) = svc.KayitOl(txtAd.Text, txtSoyad.Text, txtEmail.Text, txtSifre.Text, txtTelefon.Text);
                if (ok) { MessageBox.Show(msg, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information); this.Close(); }
                else { lblHata.Text = msg; lblHata.Visible = true; }
            }
            catch (Exception ex) { MessageBox.Show($"Hata: {ex.Message}"); }
        }
    }
}
