using EmlakPortali.Business.Services;
using EmlakPortali.Core.Enums;
using EmlakPortali.DataAccess.Context;
using EmlakPortali.DataAccess.Repositories;
using EmlakPortali.UI.Helpers;

namespace EmlakPortali.UI.Forms
{
    public class FrmIlanDetay : Form
    {
        private int _ilanId;

        public FrmIlanDetay(int ilanId)
        {
            _ilanId = ilanId;
            this.Text = "İlan Detayı";
            this.Size = new Size(550, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            Yukle();
        }

        private void Yukle()
        {
            this.Controls.Clear();
            try
            {
                using var ctx = new EmlakDbContext();
                var ilan = new IlanService(new IlanRepository(ctx)).IlanDetayGetir(_ilanId);
                var favSvc = new FavoriService(new FavoriRepository(ctx));
                if (ilan == null) { MessageBox.Show("İlan bulunamadı."); this.Close(); return; }

                // Başlık
                var lblBaslik = new Label
                {
                    Text = ilan.Baslik,
                    Font = UITheme.SubHeaderFont,
                    ForeColor = UITheme.TextPrimary,
                    Location = new Point(15, 10),
                    Size = new Size(510, 25)
                };
                this.Controls.Add(lblBaslik);

                var lblFiyat = new Label
                {
                    Text = ilan.Fiyat.ToString("N0") + " ₺  -  " + (ilan.IlanTipiEnum == IlanTipi.Satilik ? "Satılık" : "Kiralık"),
                    Font = new Font("Segoe UI", 13, FontStyle.Bold),
                    ForeColor = UITheme.PrimaryColor,
                    Location = new Point(15, 38),
                    AutoSize = true
                };
                this.Controls.Add(lblFiyat);

                // Çizgi
                var line = new Panel { Location = new Point(15, 65), Size = new Size(505, 1), BackColor = Color.FromArgb(220, 220, 220) };
                this.Controls.Add(line);

                // Detaylar
                int y = 75, c1 = 15, c2 = 270;
                Row("İlçe:", ilan.Ilce?.IlceAdi ?? "-", c1, y); Row("Mülk Tipi:", ilan.MulkTip?.TipAdi ?? "-", c2, y); y += 28;
                Row("Oda Sayısı:", ilan.OdaSayisi > 0 ? $"{ilan.OdaSayisi}+1" : "-", c1, y); Row("Metrekare:", $"{ilan.Metrekare} m²", c2, y); y += 28;
                Row("Kat No:", ilan.KatNo > 0 ? ilan.KatNo.ToString() : "-", c1, y); Row("Bina Yaşı:", ilan.BinaYasi > 0 ? $"{ilan.BinaYasi} yıl" : "-", c2, y); y += 28;
                Row("Eşyalı:", ilan.Esyali ? "Evet" : "Hayır", c1, y); Row("Durum:", ilan.Durum.ToString(), c2, y); y += 28;
                Row("İlan Tarihi:", ilan.OlusturmaTarihi.ToString("dd.MM.yyyy"), c1, y);
                Row("İlan Sahibi:", $"{ilan.Kullanici?.Ad} {ilan.Kullanici?.Soyad}", c2, y); y += 28;
                Row("Telefon:", ilan.Kullanici?.Telefon ?? "-", c1, y);

                // Açıklama
                y += 35;
                this.Controls.Add(new Label { Text = "Açıklama", Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(15, y), AutoSize = true });
                y += 22;
                this.Controls.Add(new TextBox
                {
                    Text = ilan.Aciklama ?? "-",
                    Font = UITheme.NormalFont,
                    Multiline = true,
                    ReadOnly = true,
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = Color.FromArgb(248, 248, 248),
                    Location = new Point(15, y),
                    Size = new Size(505, 70)
                });

                // Butonlar
                y += 80;
                bool isFav = OturumYoneticisi.AktifKullanici != null && favSvc.FavoriMi(OturumYoneticisi.AktifKullanici.KullaniciID, _ilanId);
                var btnFav = new Button { Text = isFav ? "Favoriden Çıkar" : "Favoriye Ekle", Location = new Point(15, y), Size = new Size(150, 32) };
                UITheme.StilUygulaButon(btnFav, isFav ? UITheme.DangerColor : UITheme.SecondaryColor);
                btnFav.Click += (s, e) =>
                {
                    if (OturumYoneticisi.AktifKullanici == null) return;
                    try
                    {
                        using var c2x = new EmlakDbContext();
                        var fs = new FavoriService(new FavoriRepository(c2x));
                        if (isFav) fs.FavoridenCikar(OturumYoneticisi.AktifKullanici.KullaniciID, _ilanId);
                        else fs.FavoriyeEkle(OturumYoneticisi.AktifKullanici.KullaniciID, _ilanId);
                        Yukle();
                    }
                    catch (Exception ex) { MessageBox.Show($"Hata: {ex.Message}"); }
                };
                this.Controls.Add(btnFav);

                var btnKapat = new Button { Text = "Kapat", Location = new Point(420, y), Size = new Size(100, 32) };
                UITheme.StilUygulaButon(btnKapat, UITheme.TextSecondary);
                btnKapat.Click += (s, e) => this.Close();
                this.Controls.Add(btnKapat);
            }
            catch (Exception ex) { MessageBox.Show($"Hata: {ex.Message}"); }
        }

        private void Row(string lbl, string val, int x, int y)
        {
            this.Controls.Add(new Label { Text = lbl, Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = UITheme.TextSecondary, Location = new Point(x, y), AutoSize = true });
            this.Controls.Add(new Label { Text = val, Font = UITheme.NormalFont, ForeColor = UITheme.TextPrimary, Location = new Point(x + 95, y), AutoSize = true });
        }
    }
}
