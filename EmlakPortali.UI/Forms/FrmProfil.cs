using EmlakPortali.Business.Services;
using EmlakPortali.DataAccess.Context;
using EmlakPortali.DataAccess.Repositories;
using EmlakPortali.UI.Helpers;

namespace EmlakPortali.UI.Forms
{
    public class FrmProfil : Form
    {
        private TextBox txtAd, txtSoyad, txtEmail, txtTelefon, txtYeniSifre;

        public FrmProfil()
        {
            this.Text = "Profilim";
            this.Size = new Size(380, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.MinimizeBox = false;
            this.BackColor = Color.White;

            var lblBaslik = new Label
            {
                Text = "Profil Bilgileri",
                Font = UITheme.SubHeaderFont,
                ForeColor = UITheme.PrimaryColor,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 35
            };
            this.Controls.Add(lblBaslik);

            int x = 30, y = 45, w = 300;
            txtAd = AddField("Ad", x, ref y, w);
            txtSoyad = AddField("Soyad", x, ref y, w);
            txtEmail = AddField("E-posta (değiştirilemez)", x, ref y, w); txtEmail.ReadOnly = true; txtEmail.BackColor = Color.FromArgb(240, 240, 240);
            txtTelefon = AddField("Telefon", x, ref y, w);
            txtYeniSifre = AddField("Yeni Şifre (boş bırakılabilir)", x, ref y, w); txtYeniSifre.UseSystemPasswordChar = true;

            var btnKaydet = new Button { Text = "Güncelle", Location = new Point(x, y), Size = new Size(140, 32) };
            UITheme.StilUygulaButon(btnKaydet, UITheme.PrimaryColor);
            btnKaydet.Click += BtnKaydet_Click;
            this.Controls.Add(btnKaydet);

            var btnIptal = new Button { Text = "İptal", Location = new Point(x + 160, y), Size = new Size(140, 32) };
            UITheme.StilUygulaButon(btnIptal, UITheme.TextSecondary);
            btnIptal.Click += (s, e) => this.Close();
            this.Controls.Add(btnIptal);

            // Verileri yükle
            var k = OturumYoneticisi.AktifKullanici;
            if (k != null) { txtAd.Text = k.Ad; txtSoyad.Text = k.Soyad; txtEmail.Text = k.Email; txtTelefon.Text = k.Telefon; }
        }

        private TextBox AddField(string label, int x, ref int y, int w)
        {
            this.Controls.Add(new Label { Text = label, Font = UITheme.SmallFont, Location = new Point(x, y), AutoSize = true });
            var txt = new TextBox { Location = new Point(x, y + 18), Size = new Size(w, 26), Font = UITheme.NormalFont, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(txt); y += 48;
            return txt;
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (OturumYoneticisi.AktifKullanici == null) return;
            try
            {
                using var ctx = new EmlakDbContext();
                var svc = new KullaniciService(new KullaniciRepository(ctx));
                var (ok, msg) = svc.ProfilGuncelle(OturumYoneticisi.AktifKullanici.KullaniciID,
                    txtAd.Text, txtSoyad.Text, txtTelefon.Text,
                    string.IsNullOrWhiteSpace(txtYeniSifre.Text) ? null : txtYeniSifre.Text);

                if (ok)
                {
                    // Oturum bilgilerini güncelle
                    OturumYoneticisi.AktifKullanici.Ad = txtAd.Text;
                    OturumYoneticisi.AktifKullanici.Soyad = txtSoyad.Text;
                    OturumYoneticisi.AktifKullanici.Telefon = txtTelefon.Text;
                    MessageBox.Show(msg, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else { MessageBox.Show(msg, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            }
            catch (Exception ex) { MessageBox.Show($"Hata: {ex.Message}"); }
        }
    }
}
