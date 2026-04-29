using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{
    public class KitaplarPanel : Panel
    {
        private DataGridView dgv = null!;
        private TextBox txtArama = null!;
        private Button btnEkle = null!, btnDuzenle = null!, btnSil = null!, btnDetay = null!;
        private Label lblToplamKitap = null!;

        public KitaplarPanel()
        {
            BuildUI();
            RefreshData();
        }

        private void BuildUI()
        {
            this.BackColor = Color.FromArgb(245, 247, 250);

            var toolbar = new Panel { Height = 55, Dock = DockStyle.Top, BackColor = Color.White, Padding = new Padding(10, 8, 10, 8) };

            txtArama = new TextBox
            {
                PlaceholderText = "🔍  Kitap adı, ISBN, yazar veya kategori ara...",
                Font = new Font("Segoe UI", 10f), Width = 350, Height = 32,
                Location = new Point(10, 11), BorderStyle = BorderStyle.FixedSingle
            };
            txtArama.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) RefreshData(); };

            var btnAra = MakeBtn("Ara", Color.FromArgb(52, 152, 219), 70);
            btnAra.Location = new Point(370, 11);
            btnAra.Click += (s, e) => RefreshData();

            btnEkle = MakeBtn("➕ Yeni Kitap", Color.FromArgb(46, 204, 113), 110);
            btnEkle.Location = new Point(455, 11);
            btnEkle.Click += (s, e) => { using var f = new KitapForm(null); if (f.ShowDialog() == DialogResult.OK) RefreshData(); };

            btnDuzenle = MakeBtn("✏️ Düzenle", Color.FromArgb(52, 152, 219), 100);
            btnDuzenle.Location = new Point(575, 11);
            btnDuzenle.Click += BtnDuzenle_Click;

            btnSil = MakeBtn("🗑️ Sil", Color.FromArgb(231, 76, 60), 80);
            btnSil.Location = new Point(685, 11);
            btnSil.Click += BtnSil_Click;

            btnDetay = MakeBtn("📋 Ödünç Geçmişi", Color.FromArgb(155, 89, 182), 135);
            btnDetay.Location = new Point(775, 11);
            btnDetay.Click += BtnDetay_Click;

            lblToplamKitap = new Label { Text = "Toplam: 0 kitap", Font = new Font("Segoe UI", 9f), ForeColor = Color.Gray, AutoSize = true, Location = new Point(925, 18) };
            toolbar.Controls.AddRange(new Control[] { txtArama, btnAra, btnEkle, btnDuzenle, btnSil, btnDetay, lblToplamKitap });

            dgv = new DataGridView
            {
                Dock = DockStyle.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                RowHeadersVisible = false, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false, ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9.5f), ColumnHeadersHeight = 40,
                RowTemplate = { Height = 38 }, GridColor = Color.FromArgb(230, 235, 240),
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                EnableHeadersVisualStyles = false
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 82, 118);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 230, 250);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "kitap_id", HeaderText = "ID", FillWeight = 4 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "isbn", HeaderText = "ISBN", FillWeight = 14 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "baslik", HeaderText = "Kitap Adı", FillWeight = 25 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "yazar", HeaderText = "Yazar", FillWeight = 16 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "kategori", HeaderText = "Kategori", FillWeight = 10 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "yil", HeaderText = "Yıl", FillWeight = 6 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "toplam", HeaderText = "Toplam", FillWeight = 7 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "mevcut", HeaderText = "Mevcut", FillWeight = 7 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "oduncteki", HeaderText = "Ödünçte", FillWeight = 7 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "raf", HeaderText = "Raf No", FillWeight = 8 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "durum", HeaderText = "Stok Durumu", FillWeight = 8 });

            var contentPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            contentPanel.Controls.Add(dgv);
            this.Controls.Add(contentPanel);
            this.Controls.Add(toolbar);
        }

        private Button MakeBtn(string text, Color color, int width)
        {
            var b = new Button
            {
                Text = text, BackColor = color, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Size = new Size(width, 32),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        public void RefreshData()
        {
            dgv.Rows.Clear();
            var kitaplar = DB.GetKitaplar(txtArama.Text.Trim());
            lblToplamKitap.Text = $"Toplam: {kitaplar.Count} kitap";
            foreach (var k in kitaplar)
            {
                string durumStr = k.MevcutStok == 0 ? "🔴 Tükendi" : k.MevcutStok < 2 ? "🟡 Az" : "🟢 Var";
                int row = dgv.Rows.Add(k.KitapId, k.Isbn, k.Baslik, k.YazarAdi, k.KategoriAdi, k.YayinYili, k.ToplamStok, k.MevcutStok, k.OdunctekiSayi, k.RafNo, durumStr);
                if (k.MevcutStok == 0) dgv.Rows[row].DefaultCellStyle.ForeColor = Color.FromArgb(180, 80, 80);
                else if (k.MevcutStok < 2) dgv.Rows[row].DefaultCellStyle.ForeColor = Color.FromArgb(150, 100, 0);
            }
        }

        private Kitap? GetSeciliKitap()
        {
            if (dgv.SelectedRows.Count == 0) { MessageBox.Show("Lütfen bir kitap seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); return null; }
            int id = (int)dgv.SelectedRows[0].Cells["kitap_id"].Value;
            var kitaplar = DB.GetKitaplar();
            return kitaplar.Find(k => k.KitapId == id);
        }

        private void BtnDuzenle_Click(object? sender, EventArgs e)
        {
            var k = GetSeciliKitap(); if (k == null) return;
            using var f = new KitapForm(k);
            if (f.ShowDialog() == DialogResult.OK) RefreshData();
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            var k = GetSeciliKitap(); if (k == null) return;
            if (MessageBox.Show($"'{k.Baslik}' kitabını silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            if (!DB.KitapSil(k.KitapId))
                MessageBox.Show("Bu kitabın aktif ödünç işlemi var, silinemez!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else { MessageBox.Show("Kitap silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information); RefreshData(); }
        }

        private void BtnDetay_Click(object? sender, EventArgs e)
        {
            var k = GetSeciliKitap(); if (k == null) return;
            var islemler = DB.GetOduncIslemleri(kitapId: k.KitapId);
            if (islemler.Count == 0) { MessageBox.Show("Bu kitap için ödünç geçmişi yok."); return; }
            using var frm = new KitapDetayForm(k, islemler);
            frm.ShowDialog();
        }
    }

    // ── KİTAP EKLEME/DÜZENLEME FORMU ────────────────────────────────────────────

    public class KitapForm : Form
    {
        private TextBox txtIsbn = null!, txtBaslik = null!, txtYayinYili = null!, txtRaf = null!, txtToplamStok = null!, txtMevcutStok = null!;
        private ComboBox cmbYazar = null!, cmbKategori = null!;
        private readonly Kitap? _kitap;

        public KitapForm(Kitap? kitap)
        {
            _kitap = kitap;
            this.Text = kitap == null ? "Yeni Kitap Ekle" : "Kitap Düzenle";
            this.Size = new Size(460, 520);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9.5f);

            int y = 20;
            AddRow("ISBN", txtIsbn = new TextBox(), ref y);
            AddRow("Kitap Adı *", txtBaslik = new TextBox(), ref y);

            // Yazar combobox
            this.Controls.Add(new Label { Text = "Yazar *", Location = new Point(20, y + 3), AutoSize = true });
            cmbYazar = new ComboBox { Location = new Point(140, y), Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
            var yazarlar = DB.GetYazarlar();
            foreach (var yz in yazarlar) cmbYazar.Items.Add(new ComboItem(yz.YazarId, yz.TamAd));
            if (cmbYazar.Items.Count > 0) cmbYazar.SelectedIndex = 0;
            var btnYazarEkle = new Button { Text = "+", Location = new Point(378, y), Size = new Size(30, 23), BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnYazarEkle.FlatAppearance.BorderSize = 0;
            btnYazarEkle.Click += (s, e) => {
                using var frm = new YazarEkleForm();
                if (frm.ShowDialog() == DialogResult.OK) { var yzs = DB.GetYazarlar(); cmbYazar.Items.Clear(); foreach (var z in yzs) cmbYazar.Items.Add(new ComboItem(z.YazarId, z.TamAd)); cmbYazar.SelectedIndex = cmbYazar.Items.Count - 1; }
            };
            this.Controls.AddRange(new Control[] { cmbYazar, btnYazarEkle });
            y += 38;

            // Kategori combobox
            this.Controls.Add(new Label { Text = "Kategori *", Location = new Point(20, y + 3), AutoSize = true });
            cmbKategori = new ComboBox { Location = new Point(140, y), Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
            var kategoriler = DB.GetKategoriler();
            foreach (var kat in kategoriler) cmbKategori.Items.Add(new ComboItem(kat.KategoriId, kat.KategoriAdi));
            if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;
            var btnKatEkle = new Button { Text = "+", Location = new Point(378, y), Size = new Size(30, 23), BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnKatEkle.FlatAppearance.BorderSize = 0;
            btnKatEkle.Click += (s, e) => {
                string? adi = Microsoft.VisualBasic.Interaction.InputBox("Kategori adı:", "Yeni Kategori");
                if (!string.IsNullOrWhiteSpace(adi)) { DB.KategoriEkle(adi, ""); var kats = DB.GetKategoriler(); cmbKategori.Items.Clear(); foreach (var k in kats) cmbKategori.Items.Add(new ComboItem(k.KategoriId, k.KategoriAdi)); cmbKategori.SelectedIndex = cmbKategori.Items.Count - 1; }
            };
            this.Controls.AddRange(new Control[] { cmbKategori, btnKatEkle });
            y += 38;

            AddRow("Yayın Yılı", txtYayinYili = new TextBox(), ref y);
            AddRow("Raf No", txtRaf = new TextBox(), ref y);
            AddRow("Toplam Stok *", txtToplamStok = new TextBox(), ref y);
            AddRow("Mevcut Stok *", txtMevcutStok = new TextBox(), ref y);

            var btnKaydet = new Button { Text = "💾 Kaydet", DialogResult = DialogResult.OK, Location = new Point(140, y), Size = new Size(100, 32), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            btnKaydet.FlatAppearance.BorderSize = 0;
            var btnIptal = new Button { Text = "İptal", DialogResult = DialogResult.Cancel, Location = new Point(250, y), Size = new Size(80, 32), BackColor = Color.FromArgb(189, 195, 199), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnIptal.FlatAppearance.BorderSize = 0;
            this.Controls.AddRange(new Control[] { btnKaydet, btnIptal });
            btnKaydet.Click += BtnKaydet_Click;

            if (kitap != null)
            {
                txtIsbn.Text = kitap.Isbn; txtBaslik.Text = kitap.Baslik;
                txtYayinYili.Text = kitap.YayinYili.ToString(); txtRaf.Text = kitap.RafNo;
                txtToplamStok.Text = kitap.ToplamStok.ToString(); txtMevcutStok.Text = kitap.MevcutStok.ToString();
                foreach (ComboItem item in cmbYazar.Items) if (item.Id == kitap.YazarId) { cmbYazar.SelectedItem = item; break; }
                foreach (ComboItem item in cmbKategori.Items) if (item.Id == kitap.KategoriId) { cmbKategori.SelectedItem = item; break; }
            }
        }

        private void AddRow(string label, TextBox txt, ref int y)
        {
            this.Controls.Add(new Label { Text = label, Location = new Point(20, y + 3), AutoSize = true });
            txt.Location = new Point(140, y); txt.Width = 270; txt.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txt); y += 38;
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text)) { MessageBox.Show("Kitap adı zorunludur!"); this.DialogResult = DialogResult.None; return; }
            if (cmbYazar.SelectedItem == null || cmbKategori.SelectedItem == null) { MessageBox.Show("Yazar ve kategori seçiniz!"); this.DialogResult = DialogResult.None; return; }
            if (!int.TryParse(txtToplamStok.Text, out int toplam) || !int.TryParse(txtMevcutStok.Text, out int mevcut)) { MessageBox.Show("Stok sayıları geçerli bir sayı olmalıdır!"); this.DialogResult = DialogResult.None; return; }
            int.TryParse(txtYayinYili.Text, out int yil);
            var kitap = new Kitap { Isbn = txtIsbn.Text.Trim(), Baslik = txtBaslik.Text.Trim(), YazarId = ((ComboItem)cmbYazar.SelectedItem).Id, KategoriId = ((ComboItem)cmbKategori.SelectedItem).Id, YayinYili = yil, ToplamStok = toplam, MevcutStok = mevcut, RafNo = txtRaf.Text.Trim() };
            if (_kitap == null) DB.KitapEkle(kitap);
            else { kitap.KitapId = _kitap.KitapId; DB.KitapGuncelle(kitap); }
            MessageBox.Show(_kitap == null ? "Kitap eklendi." : "Kitap güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    // Kitap detay (ödünç geçmişi)
    public class KitapDetayForm : Form
    {
        public KitapDetayForm(Kitap kitap, List<OduncIslem> islemler)
        {
            this.Text = $"Kitap Ödünç Geçmişi — {kitap.Baslik}";
            this.Size = new Size(750, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9.5f);

            var info = new Label
            {
                Text = $"📖 {kitap.Baslik}   |   Raf: {kitap.RafNo}   |   Toplam Stok: {kitap.ToplamStok}   |   Mevcut: {kitap.MevcutStok}   |   Ödünçte: {kitap.OdunctekiSayi}",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                AutoSize = false, Size = new Size(730, 30), Location = new Point(10, 10),
                ForeColor = Color.FromArgb(26, 82, 118)
            };
            this.Controls.Add(info);

            var dgv = new DataGridView
            {
                Location = new Point(10, 50),
                Size = new Size(720, 360),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9f),
                RowTemplate = { Height = 35 },
                EnableHeadersVisualStyles = false
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 82, 118);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 230, 250);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Üye", FillWeight = 25 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Alış Tarihi", FillWeight = 18 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Beklenen İade", FillWeight = 18 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "İade Tarihi", FillWeight = 18 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ceza (₺)", FillWeight = 12 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Durum", FillWeight = 12 });

            foreach (var i in islemler)
            {
                int row = dgv.Rows.Add(i.UyeAdi, i.OduncTarihi.ToString("dd.MM.yyyy"), i.BeklenenIade.ToString("dd.MM.yyyy"), i.IadeTarihi?.ToString("dd.MM.yyyy") ?? "—", i.CezaTutari > 0 ? $"{i.CezaTutari:N2} ₺" : "—", i.Durum);
                if (i.Durum == "Ödünçte") dgv.Rows[row].DefaultCellStyle.BackColor = Color.FromArgb(255, 245, 220);
                if (i.CezaTutari > 0) dgv.Rows[row].Cells[4].Style.ForeColor = Color.Red;
            }
            this.Controls.Add(dgv);
        }
    }

    // Yazar ekleme formu
    public class YazarEkleForm : Form
    {
        private TextBox txtAd = null!, txtSoyad = null!, txtUyruk = null!;
        public YazarEkleForm()
        {
            this.Text = "Yeni Yazar Ekle"; this.Size = new Size(360, 240); this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog; this.MaximizeBox = false; this.BackColor = Color.White; this.Font = new Font("Segoe UI", 9.5f);
            int y = 20;
            AddRow("Ad *", txtAd = new TextBox(), ref y); AddRow("Soyad *", txtSoyad = new TextBox(), ref y); AddRow("Uyruk", txtUyruk = new TextBox { Text = "Türkiye" }, ref y);
            var btn = new Button { Text = "Kaydet", DialogResult = DialogResult.OK, Location = new Point(110, y), Size = new Size(90, 30), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) => { if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text)) { MessageBox.Show("Ad ve soyad zorunlu!"); this.DialogResult = DialogResult.None; return; } DB.YazarEkle(txtAd.Text.Trim(), txtSoyad.Text.Trim(), txtUyruk.Text.Trim()); };
            this.Controls.Add(btn);
        }
        private void AddRow(string label, TextBox txt, ref int y)
        {
            this.Controls.Add(new Label { Text = label, Location = new Point(20, y + 3), AutoSize = true });
            txt.Location = new Point(110, y); txt.Width = 210; txt.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txt); y += 38;
        }
    }

    // Helper class
    public class ComboItem
    {
        public int Id { get; }
        private string Name { get; }
        public ComboItem(int id, string name) { Id = id; Name = name; }
        public override string ToString() => Name;
    }
}
