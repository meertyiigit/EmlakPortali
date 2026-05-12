namespace EmlakPortali.UI.Helpers
{
    /// <summary>
    /// UI renk paleti ve stil sabitleri
    /// </summary>
    public static class UITheme
    {
        // Ana renkler
        public static readonly Color PrimaryColor = Color.FromArgb(51, 122, 183);       // Standart mavi
        public static readonly Color PrimaryDark = Color.FromArgb(40, 96, 144);          // Koyu mavi
        public static readonly Color SecondaryColor = Color.FromArgb(92, 184, 92);       // Yeşil
        public static readonly Color AccentColor = Color.FromArgb(240, 173, 78);         // Sarı/turuncu
        public static readonly Color DangerColor = Color.FromArgb(217, 83, 79);          // Kırmızı

        // Arka plan
        public static readonly Color BackgroundColor = Color.FromArgb(240, 240, 240);
        public static readonly Color CardBackground = Color.White;
        public static readonly Color SidebarColor = Color.FromArgb(60, 60, 60);
        public static readonly Color HeaderColor = Color.FromArgb(80, 80, 80);

        // Metin
        public static readonly Color TextPrimary = Color.FromArgb(51, 51, 51);
        public static readonly Color TextSecondary = Color.FromArgb(119, 119, 119);
        public static readonly Color TextWhite = Color.White;

        // Font
        public static readonly Font HeaderFont = new Font("Segoe UI", 16, FontStyle.Bold);
        public static readonly Font SubHeaderFont = new Font("Segoe UI", 12, FontStyle.Bold);
        public static readonly Font NormalFont = new Font("Segoe UI", 10);
        public static readonly Font SmallFont = new Font("Segoe UI", 9);
        public static readonly Font ButtonFont = new Font("Segoe UI", 9, FontStyle.Bold);

        /// <summary>
        /// Buton stili uygula
        /// </summary>
        public static void StilUygulaButon(Button btn, Color renk)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = renk;
            btn.BackColor = renk;
            btn.ForeColor = TextWhite;
            btn.Font = ButtonFont;
            btn.Cursor = Cursors.Hand;
        }

        /// <summary>
        /// ComboBox stili uygula
        /// </summary>
        public static void StilUygulaComboBox(ComboBox cmb)
        {
            cmb.Font = NormalFont;
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        /// <summary>
        /// DataGridView stili uygula
        /// </summary>
        public static void StilUygulaDataGridView(DataGridView dgv)
        {
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.BackgroundColor = CardBackground;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(220, 220, 220);
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.Font = NormalFont;

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = PrimaryColor;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextWhite;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 34;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = TextPrimary;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(51, 122, 183);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Padding = new Padding(3);
            dgv.RowTemplate.Height = 30;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 248);
        }
    }
}
