using EmlakPortali.Business.Services;
using EmlakPortali.Core.DTOs;
using EmlakPortali.Core.Entities;
using EmlakPortali.Core.Enums;
using EmlakPortali.DataAccess.Context;
using EmlakPortali.DataAccess.Repositories;
using EmlakPortali.UI.Helpers;

namespace EmlakPortali.UI.Forms
{
    public class FrmIlanListesi : Form
    {
        private DataGridView dgvIlanlar;
        private ComboBox cmbIlce, cmbMulkTip, cmbIlanTipi;
        private TextBox txtMinFiyat, txtMaxFiyat;
        private Button btnAra, btnTemizle;
        private Label lblSonuc;
        private bool _benimIlanlarim;
        private List<Ilan> _ilanlar = new();

        public FrmIlanListesi(bool benimIlanlarim = false)
        {
            _benimIlanlarim = benimIlanlarim;
            this.Text = benimIlanlarim ? "İlanlarım" : "Tüm İlanlar";
            this.Size = new Size(900, 550);
            this.BackColor = UITheme.BackgroundColor;

            var pnlFiltre = new Panel { Dock = DockStyle.Top, Height = 90, BackColor = Color.White, Padding = new Padding(8) };
            pnlFiltre.Controls.Add(new Label { Text = benimIlanlarim ? "İlanlarım" : "İlan Ara", Font = UITheme.SubHeaderFont, Location = new Point(8, 5), AutoSize = true });

            int y = 35;
            pnlFiltre.Controls.Add(new Label { Text = "İlçe:", Font = UITheme.SmallFont, Location = new Point(8, y + 3), AutoSize = true });
            cmbIlce = new ComboBox { Location = new Point(40, y), Size = new Size(120, 26) }; UITheme.StilUygulaComboBox(cmbIlce);

            pnlFiltre.Controls.Add(new Label { Text = "Tür:", Font = UITheme.SmallFont, Location = new Point(168, y + 3), AutoSize = true });
            cmbMulkTip = new ComboBox { Location = new Point(195, y), Size = new Size(100, 26) }; UITheme.StilUygulaComboBox(cmbMulkTip);

            pnlFiltre.Controls.Add(new Label { Text = "Tip:", Font = UITheme.SmallFont, Location = new Point(303, y + 3), AutoSize = true });
            cmbIlanTipi = new ComboBox { Location = new Point(328, y), Size = new Size(90, 26) }; UITheme.StilUygulaComboBox(cmbIlanTipi);
            cmbIlanTipi.Items.AddRange(new object[] { "Tümü", "Satılık", "Kiralık" }); cmbIlanTipi.SelectedIndex = 0;

            pnlFiltre.Controls.Add(new Label { Text = "Min ₺:", Font = UITheme.SmallFont, Location = new Point(426, y + 3), AutoSize = true });
            txtMinFiyat = new TextBox { Location = new Point(470, y), Size = new Size(80, 26), Font = UITheme.SmallFont, BorderStyle = BorderStyle.FixedSingle };

            pnlFiltre.Controls.Add(new Label { Text = "Max ₺:", Font = UITheme.SmallFont, Location = new Point(558, y + 3), AutoSize = true });
            txtMaxFiyat = new TextBox { Location = new Point(603, y), Size = new Size(80, 26), Font = UITheme.SmallFont, BorderStyle = BorderStyle.FixedSingle };

            btnAra = new Button { Text = "Ara", Location = new Point(695, y - 2), Size = new Size(60, 28) };
            UITheme.StilUygulaButon(btnAra, UITheme.PrimaryColor); btnAra.Click += (s, e) => Yukle();

            btnTemizle = new Button { Text = "Temizle", Location = new Point(760, y - 2), Size = new Size(70, 28) };
            UITheme.StilUygulaButon(btnTemizle, UITheme.TextSecondary);
            btnTemizle.Click += (s, e) => { cmbIlce.SelectedIndex = 0; cmbMulkTip.SelectedIndex = 0; cmbIlanTipi.SelectedIndex = 0; txtMinFiyat.Clear(); txtMaxFiyat.Clear(); Yukle(); };

            lblSonuc = new Label { Font = UITheme.SmallFont, ForeColor = UITheme.TextSecondary, Location = new Point(8, 65), AutoSize = true };
            pnlFiltre.Controls.AddRange(new Control[] { cmbIlce, cmbMulkTip, cmbIlanTipi, txtMinFiyat, txtMaxFiyat, btnAra, btnTemizle, lblSonuc });

            var pnlBtn = new Panel { Dock = DockStyle.Bottom, Height = 40, BackColor = Color.White };
            var btnDetay = new Button { Text = "Detay", Size = new Size(100, 30), Location = new Point(8, 5) };
            UITheme.StilUygulaButon(btnDetay, UITheme.PrimaryColor);
            btnDetay.Click += (s, e) => DetayAc();
            pnlBtn.Controls.Add(btnDetay);

            if (benimIlanlarim)
            {
                var btnDuzenle = new Button { Text = "Düzenle", Size = new Size(100, 30), Location = new Point(115, 5) };
                UITheme.StilUygulaButon(btnDuzenle, UITheme.AccentColor);
                btnDuzenle.Click += (s, e) => { var i = SeciliIlan(); if (i != null) { new FrmIlanEkle(i.IlanID).ShowDialog(); Yukle(); } };
                pnlBtn.Controls.Add(btnDuzenle);

                var btnSil = new Button { Text = "Sil", Size = new Size(80, 30), Location = new Point(222, 5) };
                UITheme.StilUygulaButon(btnSil, UITheme.DangerColor);
                btnSil.Click += (s, e) => SilIlan();
                pnlBtn.Controls.Add(btnSil);
            }

            dgvIlanlar = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StilUygulaDataGridView(dgvIlanlar);
            dgvIlanlar.CellDoubleClick += (s, e) => DetayAc();

            this.Controls.Add(dgvIlanlar);
            this.Controls.Add(pnlBtn);
            this.Controls.Add(pnlFiltre);

            FiltreleriYukle();
            Yukle();
        }

        private void FiltreleriYukle()
        {
            try
            {
                using var ctx = new EmlakDbContext();
                var repo = new SehirIlceRepository(ctx);
                cmbIlce.Items.Clear(); cmbIlce.Items.Add(new ComboItem(0, "Tümü"));
                foreach (var il in repo.TumIlceler()) cmbIlce.Items.Add(new ComboItem(il.IlceID, il.IlceAdi));
                cmbIlce.SelectedIndex = 0;
                cmbMulkTip.Items.Clear(); cmbMulkTip.Items.Add(new ComboItem(0, "Tümü"));
                foreach (var m in repo.TumMulkTipleri()) cmbMulkTip.Items.Add(new ComboItem(m.MulkTipID, m.TipAdi));
                cmbMulkTip.SelectedIndex = 0;
            }
            catch { }
        }

        private void Yukle()
        {
            try
            {
                using var ctx = new EmlakDbContext();
                var svc = new IlanService(new IlanRepository(ctx));
                if (_benimIlanlarim && OturumYoneticisi.AktifKullanici != null)
                    _ilanlar = svc.KullanicininIlanlari(OturumYoneticisi.AktifKullanici.KullaniciID);
                else
                {
                    var f = new IlanFiltre();
                    if (cmbIlce.SelectedItem is ComboItem il && il.Id > 0) f.IlceID = il.Id;
                    if (cmbMulkTip.SelectedItem is ComboItem mt && mt.Id > 0) f.MulkTipID = mt.Id;
                    if (cmbIlanTipi.SelectedIndex == 1) f.IlanTipi = IlanTipi.Satilik;
                    else if (cmbIlanTipi.SelectedIndex == 2) f.IlanTipi = IlanTipi.Kiralik;
                    if (decimal.TryParse(txtMinFiyat.Text, out var min)) f.MinFiyat = min;
                    if (decimal.TryParse(txtMaxFiyat.Text, out var max)) f.MaxFiyat = max;
                    _ilanlar = svc.IlanlariFiltrele(f);
                }
                dgvIlanlar.Rows.Clear(); dgvIlanlar.Columns.Clear();
                dgvIlanlar.Columns.AddRange(new[] {
                    new DataGridViewTextBoxColumn { Name = "Baslik", HeaderText = "Başlık", Width = 220 },
                    new DataGridViewTextBoxColumn { Name = "Ilce", HeaderText = "İlçe" },
                    new DataGridViewTextBoxColumn { Name = "Tip", HeaderText = "Tür" },
                    new DataGridViewTextBoxColumn { Name = "IlanTipi", HeaderText = "Satılık/Kiralık" },
                    new DataGridViewTextBoxColumn { Name = "Fiyat", HeaderText = "Fiyat" },
                    new DataGridViewTextBoxColumn { Name = "Oda", HeaderText = "Oda", Width = 50 },
                    new DataGridViewTextBoxColumn { Name = "M2", HeaderText = "m²", Width = 50 },
                    new DataGridViewTextBoxColumn { Name = "Durum", HeaderText = "Durum" }
                });
                foreach (var i in _ilanlar)
                    dgvIlanlar.Rows.Add(i.Baslik, i.Ilce?.IlceAdi, i.MulkTip?.TipAdi,
                        i.IlanTipiEnum == IlanTipi.Satilik ? "Satılık" : "Kiralık",
                        i.Fiyat.ToString("N0") + " ₺", i.OdaSayisi > 0 ? $"{i.OdaSayisi}+1" : "-",
                        i.Metrekare.ToString(), i.Durum.ToString());
                lblSonuc.Text = $"{_ilanlar.Count} ilan bulundu.";
            }
            catch (Exception ex) { MessageBox.Show($"Hata: {ex.Message}"); }
        }

        private Ilan? SeciliIlan()
        {
            if (dgvIlanlar.SelectedRows.Count > 0) { int idx = dgvIlanlar.SelectedRows[0].Index; if (idx >= 0 && idx < _ilanlar.Count) return _ilanlar[idx]; }
            MessageBox.Show("Lütfen bir ilan seçin."); return null;
        }

        private void DetayAc() { var i = SeciliIlan(); if (i != null) new FrmIlanDetay(i.IlanID).ShowDialog(); }

        private void SilIlan()
        {
            var i = SeciliIlan(); if (i == null) return;
            if (MessageBox.Show("Bu ilanı silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try { using var ctx = new EmlakDbContext(); new IlanService(new IlanRepository(ctx)).IlanSil(i.IlanID); Yukle(); }
                catch (Exception ex) { MessageBox.Show($"Hata: {ex.Message}"); }
            }
        }
    }

    public class ComboItem
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public ComboItem(int id, string text) { Id = id; Text = text; }
        public override string ToString() => Text;
    }
}
