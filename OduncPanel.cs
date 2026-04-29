using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{
    public class OduncPanel : Panel
    {
        private DataGridView dgv = null!;
        private ComboBox cmbDurum = null!;
        private TextBox txtArama = null!;
        private Button btnYeniOdunc = null!, btnIadeEt = null!;
        private Label lblToplamIslem = null!;
        private List<OduncIslem> _islemler = new();

        public OduncPanel()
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
                PlaceholderText = "🔍  Üye adı veya kitap adı...",
                Font = new Font("Segoe UI", 10f), Width = 250, Height = 32,
                Location = new Point(10, 11), BorderStyle = BorderStyle.FixedSingle
            };
            txtArama.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) RefreshData(); };

            cmbDurum = new ComboBox
            {
                Font = new Font("Segoe UI", 9.5f), Width = 140,
                Location = new Point(270, 14), DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbDurum.Items.AddRange(new[] { "Tümü", "Ödünçte", "İade Edildi" });
            cmbDurum.SelectedIndex = 0;
            cmbDurum.SelectedIndexChanged += (s, e) => RefreshData();

            var btnAra = MakeBtn("Ara", Color.FromArgb(52, 152, 219), 70);
            btnAra.Location = new Point(420, 11);
            btnAra.Click += (s, e) => RefreshData();

            btnYeniOdunc = MakeBtn("📤 Yeni Ödünç Ver", Color.FromArgb(46, 204, 113), 145);
            btnYeniOdunc.Location = new Point(505, 11);
            btnYeniOdunc.Click += BtnYeniOdunc_Click;

            btnIadeEt = MakeBtn("📥 İade Al", Color.FromArgb(230, 126, 34), 95);
            btnIadeEt.Location = new Point(660, 11);
            btnIadeEt.Click += BtnIadeEt_Click;

            lblToplamIslem = new Label { Text = "Toplam: 0 işlem", Font = new Font("Segoe UI", 9f), ForeColor = Color.Gray, AutoSize = true, Location = new Point(770, 18) };

            toolbar.Controls.AddRange(new Control[] { txtArama, cmbDurum, btnAra, btnYeniOdunc, btnIadeEt, lblToplamIslem });

            // Özet çubukları
            var summaryBar = new Panel { Height = 45, Dock = DockStyle.Top, BackColor = Color.FromArgb(240, 244, 248), Padding = new Padding(15, 0, 15, 0) };
            var lblOzet = new Label
            {
                AutoSize = true, Location = new Point(15, 14),
                Font = new Font("Segoe UI", 9f), ForeColor = Color.FromArgb(80, 80, 80)
            };
            lblOzet.Text = "Son 30 günlük ödünç işlemleri listelenmektedir.";
            summaryBar.Controls.Add(lblOzet);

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

            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "islem_id", HeaderText = "ID", FillWeight = 4 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "uye", HeaderText = "Üye", FillWeight = 18 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "kitap", HeaderText = "Kitap", FillWeight = 25 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "odunc_tarihi", HeaderText = "Ödünç Tarihi", FillWeight = 12 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "beklenen", HeaderText = "Beklenen İade", FillWeight = 12 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "iade_tarihi", HeaderText = "İade Tarihi", FillWeight = 12 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "ceza", HeaderText = "Ceza (₺)", FillWeight = 9 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "durum", HeaderText = "Durum", FillWeight = 10 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "gecikme", HeaderText = "Gecikme", FillWeight = 8 });

            var contentPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 5, 0, 0) };
            contentPanel.Controls.Add(dgv);
            this.Controls.Add(contentPanel);
            this.Controls.Add(summaryBar);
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
            string? durum = cmbDurum.SelectedItem?.ToString();
            if (durum == "Tümü") durum = null;

            _islemler = DB.GetOduncIslemleri(durum: durum);

            // Arama filtresi (client-side)
            string ara = txtArama.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(ara))
                _islemler = _islemler.FindAll(i => i.UyeAdi.ToLower().Contains(ara) || i.KitapBaslik.ToLower().Contains(ara));

            lblToplamIslem.Text = $"Toplam: {_islemler.Count} işlem";

            foreach (var i in _islemler)
            {
                int gecGun = 0;
                string gecStr = "—";
                if (i.Durum == "Ödünçte")
                {
                    gecGun = (DateTime.Today - i.BeklenenIade).Days;
                    if (gecGun > 0) gecStr = $"⚠️ {gecGun} gün";
                    else gecStr = gecGun == 0 ? "Bugün" : $"{-gecGun} gün kaldı";
                }

                int row = dgv.Rows.Add(
                    i.IslemId, i.UyeAdi, i.KitapBaslik,
                    i.OduncTarihi.ToString("dd.MM.yyyy"),
                    i.BeklenenIade.ToString("dd.MM.yyyy"),
                    i.IadeTarihi?.ToString("dd.MM.yyyy") ?? "—",
                    i.CezaTutari > 0 ? $"{i.CezaTutari:N2} ₺" : "—",
                    i.Durum == "Ödünçte" ? "📤 Ödünçte" : "✅ İade Edildi",
                    gecStr
                );

                if (i.Durum == "Ödünçte")
                {
                    if (gecGun > 0)
                        dgv.Rows[row].DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 230);
                    else
                        dgv.Rows[row].DefaultCellStyle.BackColor = Color.FromArgb(240, 255, 240);
                }
                if (i.CezaTutari > 0) dgv.Rows[row].Cells["ceza"].Style.ForeColor = Color.Red;
                if (gecGun > 0) dgv.Rows[row].Cells["gecikme"].Style.ForeColor = Color.Red;
            }
        }

        private void BtnYeniOdunc_Click(object? sender, EventArgs e)
        {
            using var frm = new YeniOduncForm();
            if (frm.ShowDialog() == DialogResult.OK) RefreshData();
        }

        private void BtnIadeEt_Click(object? sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) { MessageBox.Show("Lütfen bir işlem satırı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            int idx = dgv.SelectedRows[0].Index;
            if (idx >= _islemler.Count) return;
            var islem = _islemler[idx];
            if (islem.Durum != "Ödünçte") { MessageBox.Show("Bu kitap zaten iade edilmiş.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            using var frm = new IadeForm(islem);
            if (frm.ShowDialog() == DialogResult.OK) RefreshData();
        }
    }

    // ── YENİ ÖDÜNÇ FORMU ────────────────────────────────────────────────────────

    public class YeniOduncForm : Form
    {
        private ComboBox cmbUye = null!, cmbKitap = null!;
        private DateTimePicker dtpOdunc = null!, dtpBeklenen = null!;

        public YeniOduncForm()
        {
            this.Text = "Yeni Ödünç Verme İşlemi";
            this.Size = new Size(480, 330);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9.5f);

            int y = 20;

            // Üye seçimi
            AddLabel("Üye *", y);
            cmbUye = new ComboBox { Location = new Point(140, y), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList, MaxDropDownItems = 15 };
            var uyeler = DB.GetUyeler();
            foreach (var u in uyeler) if (u.Aktif) cmbUye.Items.Add(new ComboItem(u.UyeId, $"{u.TamAd} ({u.OgrenciNo})"));
            if (cmbUye.Items.Count > 0) cmbUye.SelectedIndex = 0;
            this.Controls.Add(cmbUye);
            y += 42;

            // Kitap seçimi
            AddLabel("Kitap *", y);
            cmbKitap = new ComboBox { Location = new Point(140, y), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList, MaxDropDownItems = 15 };
            var kitaplar = DB.GetKitaplar();
            foreach (var k in kitaplar) if (k.MevcutStok > 0) cmbKitap.Items.Add(new ComboItem(k.KitapId, $"{k.Baslik} ({k.MevcutStok} adet)"));
            if (cmbKitap.Items.Count > 0) cmbKitap.SelectedIndex = 0;
            this.Controls.Add(cmbKitap);
            y += 42;

            // Ödünç tarihi
            AddLabel("Ödünç Tarihi", y);
            dtpOdunc = new DateTimePicker { Location = new Point(140, y), Width = 200, Value = DateTime.Today, Format = DateTimePickerFormat.Short };
            dtpOdunc.ValueChanged += (s, e) => dtpBeklenen.MinDate = dtpOdunc.Value.AddDays(1);
            this.Controls.Add(dtpOdunc);
            y += 42;

            // Beklenen iade
            AddLabel("Beklenen İade *", y);
            dtpBeklenen = new DateTimePicker { Location = new Point(140, y), Width = 200, Value = DateTime.Today.AddDays(14), Format = DateTimePickerFormat.Short, MinDate = DateTime.Today.AddDays(1) };
            this.Controls.Add(dtpBeklenen);
            y += 42;

            var not = new Label { Text = "💡 Sadece mevcut stoğu olan kitaplar ve aktif üyeler listelenmektedir.", Font = new Font("Segoe UI", 8.5f), ForeColor = Color.FromArgb(100, 120, 140), AutoSize = true, Location = new Point(20, y) };
            this.Controls.Add(not);
            y += 32;

            var btnKaydet = new Button { Text = "📤 Ödünç Ver", DialogResult = DialogResult.OK, Location = new Point(140, y), Size = new Size(120, 34), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Cursor = Cursors.Hand };
            btnKaydet.FlatAppearance.BorderSize = 0;
            var btnIptal = new Button { Text = "İptal", DialogResult = DialogResult.Cancel, Location = new Point(270, y), Size = new Size(80, 34), BackColor = Color.FromArgb(189, 195, 199), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnIptal.FlatAppearance.BorderSize = 0;
            this.Controls.AddRange(new Control[] { btnKaydet, btnIptal });
            btnKaydet.Click += BtnKaydet_Click;
        }

        private void AddLabel(string text, int y)
        {
            this.Controls.Add(new Label { Text = text, Location = new Point(20, y + 3), AutoSize = true, Font = new Font("Segoe UI", 9.5f) });
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (cmbUye.SelectedItem == null || cmbKitap.SelectedItem == null)
            { MessageBox.Show("Lütfen üye ve kitap seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); this.DialogResult = DialogResult.None; return; }
            if (dtpBeklenen.Value <= dtpOdunc.Value)
            { MessageBox.Show("Beklenen iade tarihi, ödünç tarihinden sonra olmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); this.DialogResult = DialogResult.None; return; }
            try
            {
                int uyeId = ((ComboItem)cmbUye.SelectedItem).Id;
                int kitapId = ((ComboItem)cmbKitap.SelectedItem).Id;
                DB.OduncEkle(uyeId, kitapId, dtpOdunc.Value, dtpBeklenen.Value);
                MessageBox.Show("✅ Ödünç işlemi başarıyla kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); this.DialogResult = DialogResult.None; }
        }
    }

    // ── İADE FORMU ──────────────────────────────────────────────────────────────

    public class IadeForm : Form
    {
        private readonly OduncIslem _islem;
        private DateTimePicker dtpIade = null!;

        public IadeForm(OduncIslem islem)
        {
            _islem = islem;
            this.Text = "Kitap İade Al";
            this.Size = new Size(420, 300);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9.5f);

            int y = 20;
            AddInfo("Üye:", islem.UyeAdi, ref y);
            AddInfo("Kitap:", islem.KitapBaslik, ref y);
            AddInfo("Ödünç Tarihi:", islem.OduncTarihi.ToString("dd.MM.yyyy"), ref y);
            AddInfo("Beklenen İade:", islem.BeklenenIade.ToString("dd.MM.yyyy"), ref y);

            var gecGun = (DateTime.Today - islem.BeklenenIade).Days;
            if (gecGun > 0)
            {
                var uyariLbl = new Label
                {
                    Text = $"⚠️ {gecGun} gün gecikmeli! Tahmini ceza: {gecGun:N0} ₺",
                    ForeColor = Color.Red, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    AutoSize = false, Size = new Size(380, 25), Location = new Point(20, y),
                };
                this.Controls.Add(uyariLbl);
                y += 30;
            }

            this.Controls.Add(new Label { Text = "İade Tarihi:", Location = new Point(20, y + 3), AutoSize = true });
            dtpIade = new DateTimePicker { Location = new Point(150, y), Width = 200, Value = DateTime.Today, Format = DateTimePickerFormat.Short };
            this.Controls.Add(dtpIade);
            y += 45;

            var btnKaydet = new Button { Text = "📥 İadeyi Onayla", DialogResult = DialogResult.OK, Location = new Point(150, y), Size = new Size(130, 34), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Cursor = Cursors.Hand };
            btnKaydet.FlatAppearance.BorderSize = 0;
            var btnIptal = new Button { Text = "İptal", DialogResult = DialogResult.Cancel, Location = new Point(290, y), Size = new Size(80, 34), BackColor = Color.FromArgb(189, 195, 199), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnIptal.FlatAppearance.BorderSize = 0;
            this.Controls.AddRange(new Control[] { btnKaydet, btnIptal });
            btnKaydet.Click += BtnKaydet_Click;
        }

        private void AddInfo(string label, string value, ref int y)
        {
            this.Controls.Add(new Label { Text = label, Location = new Point(20, y), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.FromArgb(80, 80, 80) });
            this.Controls.Add(new Label { Text = value, Location = new Point(150, y), AutoSize = true, Font = new Font("Segoe UI", 9.5f) });
            y += 30;
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            try
            {
                double ceza = DB.OduncIadeEt(_islem.IslemId, dtpIade.Value);
                string mesaj = ceza > 0 ? $"✅ İade tamamlandı.\n⚠️ Gecikme cezası: {ceza:N2} ₺ olarak hesaplandı." : "✅ İade tamamlandı. Herhangi bir ceza uygulanmadı.";
                MessageBox.Show(mesaj, "İade Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); this.DialogResult = DialogResult.None; }
        }
    }
}
