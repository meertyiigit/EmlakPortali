using EmlakPortali.Business.Services;
using EmlakPortali.Core.Entities;
using EmlakPortali.Core.Enums;
using EmlakPortali.DataAccess.Context;
using EmlakPortali.DataAccess.Repositories;
using EmlakPortali.UI.Helpers;

namespace EmlakPortali.UI.Forms
{
    public class FrmIlanEkle : Form
    {
        private TextBox txtBaslik, txtAciklama, txtFiyat, txtMetrekare, txtBinaYasi, txtKatNo, txtOdaSayisi;
        private ComboBox cmbIlce, cmbMulkTip, cmbIlanTipi, cmbDurum;
        private CheckBox chkEsyali;
        private int? _ilanId;

        public FrmIlanEkle(int? ilanId = null)
        {
            _ilanId = ilanId;
            this.Text = ilanId.HasValue ? "İlan Düzenle" : "Yeni İlan Ekle";
            this.Size = new Size(480, 580);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.MinimizeBox = false;
            this.BackColor = Color.White;

            var lblBaslik = new Label
            {
                Text = ilanId.HasValue ? "İlan Düzenle" : "Yeni İlan Ekle",
                Font = UITheme.SubHeaderFont,
                ForeColor = UITheme.PrimaryColor,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 40
            };
            this.Controls.Add(lblBaslik);

            int x = 30, y = 50, w = 190;
            int x2 = 240;

            txtBaslik = AddField("Başlık", x, ref y, 400);

            int yy = y;
            this.Controls.Add(new Label { Text = "İlçe", Font = UITheme.SmallFont, Location = new Point(x, y), AutoSize = true });
            cmbIlce = new ComboBox { Location = new Point(x, y + 18), Size = new Size(w, 26) }; UITheme.StilUygulaComboBox(cmbIlce);
            this.Controls.Add(cmbIlce);

            this.Controls.Add(new Label { Text = "Mülk Tipi", Font = UITheme.SmallFont, Location = new Point(x2, y), AutoSize = true });
            cmbMulkTip = new ComboBox { Location = new Point(x2, y + 18), Size = new Size(190, 26) }; UITheme.StilUygulaComboBox(cmbMulkTip);
            this.Controls.Add(cmbMulkTip);
            y += 48;

            this.Controls.Add(new Label { Text = "İlan Tipi", Font = UITheme.SmallFont, Location = new Point(x, y), AutoSize = true });
            cmbIlanTipi = new ComboBox { Location = new Point(x, y + 18), Size = new Size(w, 26) }; UITheme.StilUygulaComboBox(cmbIlanTipi);
            cmbIlanTipi.Items.AddRange(new object[] { "Satılık", "Kiralık" }); cmbIlanTipi.SelectedIndex = 0;
            this.Controls.Add(cmbIlanTipi);

            this.Controls.Add(new Label { Text = "Fiyat (₺)", Font = UITheme.SmallFont, Location = new Point(x2, y), AutoSize = true });
            txtFiyat = new TextBox { Location = new Point(x2, y + 18), Size = new Size(190, 26), Font = UITheme.NormalFont, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(txtFiyat);
            y += 48;

            this.Controls.Add(new Label { Text = "Oda Sayısı", Font = UITheme.SmallFont, Location = new Point(x, y), AutoSize = true });
            txtOdaSayisi = new TextBox { Location = new Point(x, y + 18), Size = new Size(w, 26), Font = UITheme.NormalFont, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(txtOdaSayisi);

            this.Controls.Add(new Label { Text = "Metrekare", Font = UITheme.SmallFont, Location = new Point(x2, y), AutoSize = true });
            txtMetrekare = new TextBox { Location = new Point(x2, y + 18), Size = new Size(190, 26), Font = UITheme.NormalFont, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(txtMetrekare);
            y += 48;

            this.Controls.Add(new Label { Text = "Bina Yaşı", Font = UITheme.SmallFont, Location = new Point(x, y), AutoSize = true });
            txtBinaYasi = new TextBox { Location = new Point(x, y + 18), Size = new Size(w, 26), Font = UITheme.NormalFont, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(txtBinaYasi);

            this.Controls.Add(new Label { Text = "Kat No", Font = UITheme.SmallFont, Location = new Point(x2, y), AutoSize = true });
            txtKatNo = new TextBox { Location = new Point(x2, y + 18), Size = new Size(190, 26), Font = UITheme.NormalFont, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(txtKatNo);
            y += 48;

            chkEsyali = new CheckBox { Text = "Eşyalı", Font = UITheme.NormalFont, Location = new Point(x, y), AutoSize = true };
            this.Controls.Add(chkEsyali);

            if (ilanId.HasValue)
            {
                this.Controls.Add(new Label { Text = "Durum", Font = UITheme.SmallFont, Location = new Point(x2, y), AutoSize = true });
                cmbDurum = new ComboBox { Location = new Point(x2, y + 18), Size = new Size(190, 26) }; UITheme.StilUygulaComboBox(cmbDurum);
                cmbDurum.Items.AddRange(new object[] { "Aktif", "Pasif", "Satıldı", "Kiralandı" }); cmbDurum.SelectedIndex = 0;
                this.Controls.Add(cmbDurum);
            }
            y += 48;

            this.Controls.Add(new Label { Text = "Açıklama", Font = UITheme.SmallFont, Location = new Point(x, y), AutoSize = true });
            txtAciklama = new TextBox { Location = new Point(x, y + 18), Size = new Size(400, 55), Font = UITheme.SmallFont, BorderStyle = BorderStyle.FixedSingle, Multiline = true };
            this.Controls.Add(txtAciklama);
            y += 80;

            var btnKaydet = new Button { Text = ilanId.HasValue ? "Güncelle" : "Kaydet", Location = new Point(x, y), Size = new Size(190, 34) };
            UITheme.StilUygulaButon(btnKaydet, UITheme.PrimaryColor);
            btnKaydet.Click += BtnKaydet_Click;
            this.Controls.Add(btnKaydet);

            var btnIptal = new Button { Text = "İptal", Location = new Point(x2, y), Size = new Size(190, 34) };
            UITheme.StilUygulaButon(btnIptal, UITheme.TextSecondary);
            btnIptal.Click += (s, e) => this.Close();
            this.Controls.Add(btnIptal);

            CombolariYukle();
            if (ilanId.HasValue) IlanVerileriniYukle();
        }

        private TextBox AddField(string label, int x, ref int y, int w)
        {
            this.Controls.Add(new Label { Text = label, Font = UITheme.SmallFont, Location = new Point(x, y), AutoSize = true });
            var txt = new TextBox { Location = new Point(x, y + 18), Size = new Size(w, 26), Font = UITheme.NormalFont, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(txt); y += 48;
            return txt;
        }

        private void CombolariYukle()
        {
            try
            {
                using var ctx = new EmlakDbContext();
                var repo = new SehirIlceRepository(ctx);
                foreach (var il in repo.TumIlceler()) cmbIlce.Items.Add(new ComboItem(il.IlceID, il.IlceAdi));
                if (cmbIlce.Items.Count > 0) cmbIlce.SelectedIndex = 0;
                foreach (var m in repo.TumMulkTipleri()) cmbMulkTip.Items.Add(new ComboItem(m.MulkTipID, m.TipAdi));
                if (cmbMulkTip.Items.Count > 0) cmbMulkTip.SelectedIndex = 0;
            }
            catch { }
        }

        private void IlanVerileriniYukle()
        {
            if (!_ilanId.HasValue) return;
            try
            {
                using var ctx = new EmlakDbContext();
                var ilan = new IlanService(new IlanRepository(ctx)).IlanDetayGetir(_ilanId.Value);
                if (ilan == null) return;
                txtBaslik.Text = ilan.Baslik;
                txtAciklama.Text = ilan.Aciklama;
                txtFiyat.Text = ilan.Fiyat.ToString();
                txtMetrekare.Text = ilan.Metrekare.ToString();
                txtBinaYasi.Text = ilan.BinaYasi.ToString();
                txtKatNo.Text = ilan.KatNo.ToString();
                txtOdaSayisi.Text = ilan.OdaSayisi.ToString();
                chkEsyali.Checked = ilan.Esyali;
                cmbIlanTipi.SelectedIndex = ilan.IlanTipiEnum == IlanTipi.Satilik ? 0 : 1;
                for (int i = 0; i < cmbIlce.Items.Count; i++)
                    if (cmbIlce.Items[i] is ComboItem ci && ci.Id == ilan.IlceID) { cmbIlce.SelectedIndex = i; break; }
                for (int i = 0; i < cmbMulkTip.Items.Count; i++)
                    if (cmbMulkTip.Items[i] is ComboItem ci && ci.Id == ilan.MulkTipID) { cmbMulkTip.SelectedIndex = i; break; }
                if (cmbDurum != null)
                {
                    switch (ilan.Durum)
                    {
                        case IlanDurum.Aktif: cmbDurum.SelectedIndex = 0; break;
                        case IlanDurum.Pasif: cmbDurum.SelectedIndex = 1; break;
                        case IlanDurum.Satildi: cmbDurum.SelectedIndex = 2; break;
                        case IlanDurum.Kiralandi: cmbDurum.SelectedIndex = 3; break;
                    }
                }
            }
            catch { }
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            try
            {
                using var ctx = new EmlakDbContext();
                var svc = new IlanService(new IlanRepository(ctx));
                Ilan ilan;
                if (_ilanId.HasValue)
                {
                    ilan = svc.IlanDetayGetir(_ilanId.Value)!;
                    ilan = ctx.Ilanlar.Find(_ilanId.Value)!;
                }
                else
                {
                    ilan = new Ilan();
                    ilan.KullaniciID = OturumYoneticisi.AktifKullanici!.KullaniciID;
                }
                ilan.Baslik = txtBaslik.Text;
                ilan.Aciklama = txtAciklama.Text;
                ilan.Fiyat = decimal.TryParse(txtFiyat.Text, out var f) ? f : 0;
                ilan.Metrekare = int.TryParse(txtMetrekare.Text, out var m) ? m : 0;
                ilan.BinaYasi = int.TryParse(txtBinaYasi.Text, out var by) ? by : 0;
                ilan.KatNo = int.TryParse(txtKatNo.Text, out var kn) ? kn : 0;
                ilan.OdaSayisi = int.TryParse(txtOdaSayisi.Text, out var os) ? os : 0;
                ilan.Esyali = chkEsyali.Checked;
                ilan.IlanTipiEnum = cmbIlanTipi.SelectedIndex == 0 ? IlanTipi.Satilik : IlanTipi.Kiralik;
                ilan.IlceID = (cmbIlce.SelectedItem as ComboItem)?.Id ?? 0;
                ilan.MulkTipID = (cmbMulkTip.SelectedItem as ComboItem)?.Id ?? 0;
                if (cmbDurum != null)
                    ilan.Durum = cmbDurum.SelectedIndex switch { 0 => IlanDurum.Aktif, 1 => IlanDurum.Pasif, 2 => IlanDurum.Satildi, 3 => IlanDurum.Kiralandi, _ => IlanDurum.Aktif };
                var (ok, msg) = _ilanId.HasValue ? svc.IlanGuncelle(ilan) : svc.IlanEkle(ilan);
                if (ok) { MessageBox.Show(msg, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information); this.Close(); }
                else { MessageBox.Show(msg, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            }
            catch (Exception ex) { MessageBox.Show($"Hata: {ex.Message}"); }
        }
    }
}
