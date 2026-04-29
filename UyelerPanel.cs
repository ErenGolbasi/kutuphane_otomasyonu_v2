using System;
using System.Drawing;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{
    public class UyelerPanel : Panel
    {
        private DataGridView dgv = null!;
        private TextBox txtArama = null!;
        private Button btnEkle = null!, btnDuzenle = null!, btnSil = null!, btnDetay = null!, btnArama = null!;
        private Label lblToplamUye = null!;

        public UyelerPanel()
        {
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Padding = new Padding(15);

            // Üst toolbar
            var toolbar = new Panel { Height = 55, Dock = DockStyle.Top, BackColor = Color.White, Padding = new Padding(10, 8, 10, 8) };
            toolbar.Paint += PaintCard;

            txtArama = new TextBox
            {
                PlaceholderText = "🔍  Ad, soyad, e-posta veya öğrenci numarası ara...",
                Font = new Font("Segoe UI", 10f),
                Width = 350, Height = 32, Location = new Point(10, 11),
                BorderStyle = BorderStyle.FixedSingle
            };
            txtArama.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) LoadData(); };

            btnArama = MakeButton("Ara", Color.FromArgb(52, 152, 219), 12);
            btnArama.Location = new Point(370, 11);
            btnArama.Click += (s, e) => LoadData();

            btnEkle = MakeButton("➕ Yeni Üye", Color.FromArgb(46, 204, 113), 110);
            btnEkle.Location = new Point(500, 11);
            btnEkle.Click += BtnEkle_Click;

            btnDuzenle = MakeButton("✏️ Düzenle", Color.FromArgb(52, 152, 219), 100);
            btnDuzenle.Location = new Point(620, 11);
            btnDuzenle.Click += BtnDuzenle_Click;

            btnSil = MakeButton("🗑️ Sil", Color.FromArgb(231, 76, 60), 80);
            btnSil.Location = new Point(730, 11);
            btnSil.Click += BtnSil_Click;

            btnDetay = MakeButton("👁️ Detay", Color.FromArgb(155, 89, 182), 90);
            btnDetay.Location = new Point(820, 11);
            btnDetay.Click += BtnDetay_Click;

            lblToplamUye = new Label
            {
                Text = "Toplam: 0 üye",
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.Gray,
                AutoSize = true, Location = new Point(930, 18)
            };

            toolbar.Controls.AddRange(new Control[] { txtArama, btnArama, btnEkle, btnDuzenle, btnSil, btnDetay, lblToplamUye });

            // DataGridView
            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9.5f),
                ColumnHeadersHeight = 40,
                RowTemplate = { Height = 38 },
                GridColor = Color.FromArgb(230, 235, 240),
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
            dgv.CellDoubleClick += (s, e) => BtnDetay_Click(s, e);

            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "uye_id", HeaderText = "ID", Width = 50, FillWeight = 5 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "ad_soyad", HeaderText = "Ad Soyad", FillWeight = 20 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "ogrenci_no", HeaderText = "Öğrenci No", FillWeight = 12 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "email", HeaderText = "E-posta", FillWeight = 20 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "telefon", HeaderText = "Telefon", FillWeight = 13 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "kayit", HeaderText = "Kayıt Tarihi", FillWeight = 12 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "ceza_puan", HeaderText = "Ceza Puanı", FillWeight = 10 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "borc", HeaderText = "Borç (₺)", FillWeight = 10 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "durum", HeaderText = "Durum", FillWeight = 8 });

            var contentPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            contentPanel.Controls.Add(dgv);

            this.Controls.Add(contentPanel);
            this.Controls.Add(toolbar);
        }

        private void PaintCard(object? sender, PaintEventArgs e)
        {
            if (sender is Panel p)
            {
                e.Graphics.DrawLine(new Pen(Color.FromArgb(220, 225, 230)), 0, p.Height - 1, p.Width, p.Height - 1);
            }
        }

        private Button MakeButton(string text, Color color, int width = 80)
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

        public new void Refresh() => LoadData();

        private void LoadData()
        {
            dgv.Rows.Clear();
            var uyeler = DB.GetUyeler(txtArama.Text.Trim());
            lblToplamUye.Text = $"Toplam: {uyeler.Count} üye";
            foreach (var u in uyeler)
            {
                int row = dgv.Rows.Add(
                    u.UyeId, u.TamAd, u.OgrenciNo, u.Email, u.Telefon,
                    u.KayitTarihi.ToString("dd.MM.yyyy"),
                    u.ToplamCezaPuani.ToString("N1"),
                    u.OdenmemisCeza.ToString("N2"),
                    u.Aktif ? "✅ Aktif" : "❌ Pasif"
                );
                if (!u.Aktif) dgv.Rows[row].DefaultCellStyle.ForeColor = Color.Gray;
                if (u.OdenmemisCeza > 0) dgv.Rows[row].Cells["borc"].Style.ForeColor = Color.Red;
            }
        }

        private Uye? GetSeciliUye()
        {
            if (dgv.SelectedRows.Count == 0) { MessageBox.Show("Lütfen bir üye seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); return null; }
            int id = (int)dgv.SelectedRows[0].Cells["uye_id"].Value;
            return DB.GetUye(id);
        }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            using var frm = new UyeForm(null);
            if (frm.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void BtnDuzenle_Click(object? sender, EventArgs e)
        {
            var uye = GetSeciliUye(); if (uye == null) return;
            using var frm = new UyeForm(uye);
            if (frm.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            var uye = GetSeciliUye(); if (uye == null) return;
            if (MessageBox.Show($"'{uye.TamAd}' adlı üyeyi silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            if (!DB.UyeSil(uye.UyeId))
                MessageBox.Show("Bu üyenin aktif ödünç işlemi var, silinemez!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else { MessageBox.Show("Üye silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information); LoadData(); }
        }

        private void BtnDetay_Click(object? sender, EventArgs e)
        {
            var uye = GetSeciliUye(); if (uye == null) return;
            using var frm = new UyeDetayForm(uye);
            frm.ShowDialog();
            LoadData();
        }
    }

    // ── ÜYE EKLEME/DÜZENLEME FORMU ──────────────────────────────────────────────

    public class UyeForm : Form
    {
        private TextBox txtAd = null!, txtSoyad = null!, txtEmail = null!, txtTelefon = null!, txtOgrenciNo = null!;
        private CheckBox chkAktif = null!;
        private readonly Uye? _uye;

        public UyeForm(Uye? uye)
        {
            _uye = uye;
            this.Text = uye == null ? "Yeni Üye Ekle" : "Üye Düzenle";
            this.Size = new Size(420, 380);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9.5f);

            int y = 20;
            Add("Ad *", txtAd = new TextBox(), ref y);
            Add("Soyad *", txtSoyad = new TextBox(), ref y);
            Add("E-posta", txtEmail = new TextBox(), ref y);
            Add("Telefon", txtTelefon = new TextBox(), ref y);
            Add("Öğrenci No", txtOgrenciNo = new TextBox(), ref y);

            chkAktif = new CheckBox { Text = "Aktif Üye", Location = new Point(120, y), AutoSize = true, Checked = true };
            this.Controls.Add(chkAktif);
            y += 35;

            var btnKaydet = new Button { Text = "💾 Kaydet", DialogResult = DialogResult.OK, Location = new Point(120, y), Size = new Size(100, 32), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            btnKaydet.FlatAppearance.BorderSize = 0;
            var btnIptal = new Button { Text = "İptal", DialogResult = DialogResult.Cancel, Location = new Point(230, y), Size = new Size(80, 32), BackColor = Color.FromArgb(189, 195, 199), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnIptal.FlatAppearance.BorderSize = 0;
            this.Controls.AddRange(new Control[] { btnKaydet, btnIptal });
            btnKaydet.Click += BtnKaydet_Click;

            if (uye != null) { txtAd.Text = uye.Ad; txtSoyad.Text = uye.Soyad; txtEmail.Text = uye.Email; txtTelefon.Text = uye.Telefon; txtOgrenciNo.Text = uye.OgrenciNo; chkAktif.Checked = uye.Aktif; }
        }

        private void Add(string label, TextBox txt, ref int y)
        {
            this.Controls.Add(new Label { Text = label, Location = new Point(20, y + 3), AutoSize = true, Font = new Font("Segoe UI", 9f) });
            txt.Location = new Point(120, y); txt.Width = 250; txt.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txt); y += 38;
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
            { MessageBox.Show("Ad ve soyad zorunludur!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); this.DialogResult = DialogResult.None; return; }
            var uye = new Uye { Ad = txtAd.Text.Trim(), Soyad = txtSoyad.Text.Trim(), Email = txtEmail.Text.Trim(), Telefon = txtTelefon.Text.Trim(), OgrenciNo = txtOgrenciNo.Text.Trim(), Aktif = chkAktif.Checked };
            if (_uye == null) DB.UyeEkle(uye);
            else { uye.UyeId = _uye.UyeId; DB.UyeGuncelle(uye); }
            MessageBox.Show(_uye == null ? "Üye başarıyla eklendi." : "Üye güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    // ── ÜYE DETAY FORMU ─────────────────────────────────────────────────────────

    public class UyeDetayForm : Form
    {
        private readonly Uye _uye;

        public UyeDetayForm(Uye uye)
        {
            _uye = uye;
            this.Text = $"Üye Detayı — {uye.TamAd}";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9.5f);
            BuildUI();
        }

        private void BuildUI()
        {
            // Sol panel - üye bilgileri
            var sol = new Panel { Width = 280, Dock = DockStyle.Left, BackColor = Color.FromArgb(26, 82, 118), Padding = new Padding(20) };
            AddInfo(sol, "👤 " + _uye.TamAd, new Font("Segoe UI", 13f, FontStyle.Bold), Color.White, 20);
            AddInfo(sol, _uye.OgrenciNo != "" ? $"Öğrenci No: {_uye.OgrenciNo}" : "Öğrenci No: —", new Font("Segoe UI", 9f), Color.FromArgb(200, 230, 255), 65);
            AddInfo(sol, $"📧 {_uye.Email}", new Font("Segoe UI", 9f), Color.FromArgb(200, 230, 255), 90);
            AddInfo(sol, $"📞 {_uye.Telefon}", new Font("Segoe UI", 9f), Color.FromArgb(200, 230, 255), 115);
            AddInfo(sol, $"Kayıt: {_uye.KayitTarihi:dd.MM.yyyy}", new Font("Segoe UI", 9f), Color.FromArgb(200, 230, 255), 140);
            AddInfo(sol, _uye.Aktif ? "✅ Aktif Üye" : "❌ Pasif Üye", new Font("Segoe UI", 9.5f, FontStyle.Bold), _uye.Aktif ? Color.FromArgb(100, 255, 150) : Color.Orange, 170);

            // Ceza özeti kutucukları
            AddInfoBox(sol, "Ceza Puanı", _uye.ToplamCezaPuani.ToString("N1"), 210, Color.FromArgb(230, 126, 34));
            AddInfoBox(sol, "Ödenmemiş Borç", $"{_uye.OdenmemisCeza:N2} ₺", 265, Color.FromArgb(231, 76, 60));
            AddInfoBox(sol, "Ödenen Ceza", $"{_uye.OdenmişCeza:N2} ₺", 320, Color.FromArgb(46, 204, 113));

            // Sağ panel - sekmeler
            var sag = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5f), Padding = new Point(12, 5) };
            var tabOdunc = new TabPage("  📚 Ödünç Geçmişi  ");
            var tabCeza = new TabPage("  ⚠️ Ceza Puanları  ");
            sag.TabPages.AddRange(new[] { tabOdunc, tabCeza });

            // Ödünç geçmişi grid
            var dgvOdunc = MakeDgv();
            dgvOdunc.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Kitap", FillWeight = 35 });
            dgvOdunc.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Alış Tarihi", FillWeight = 15 });
            dgvOdunc.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Beklenen İade", FillWeight = 15 });
            dgvOdunc.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Teslim Tarihi", FillWeight = 15 });
            dgvOdunc.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ceza (₺)", FillWeight = 10 });
            dgvOdunc.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Durum", FillWeight = 10 });
            dgvOdunc.Dock = DockStyle.Fill;

            var islemler = DB.GetOduncIslemleri(uyeId: _uye.UyeId);
            foreach (var i in islemler)
            {
                int row = dgvOdunc.Rows.Add(
                    i.KitapBaslik,
                    i.OduncTarihi.ToString("dd.MM.yyyy"),
                    i.BeklenenIade.ToString("dd.MM.yyyy"),
                    i.IadeTarihi?.ToString("dd.MM.yyyy") ?? "—",
                    i.CezaTutari > 0 ? $"{i.CezaTutari:N2} ₺" : "—",
                    i.Durum
                );
                if (i.Durum == "Ödünçte") dgvOdunc.Rows[row].DefaultCellStyle.BackColor = Color.FromArgb(255, 245, 220);
                if (i.CezaTutari > 0) dgvOdunc.Rows[row].Cells[4].Style.ForeColor = Color.Red;
            }

            tabOdunc.Controls.Add(dgvOdunc);

            // Ceza puanı grid
            var dgvCeza = MakeDgv();
            dgvCeza.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Puan Değişimi", FillWeight = 20 });
            dgvCeza.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tür", FillWeight = 20 });
            dgvCeza.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Açıklama", FillWeight = 40 });
            dgvCeza.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tarih", FillWeight = 20 });
            dgvCeza.Dock = DockStyle.Fill;

            using var conn = DB.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT puan_degisim, puan_turu, aciklama, islem_zamani FROM Ceza_Puanlari WHERE uye_id=@id ORDER BY islem_zamani DESC";
            cmd.Parameters.AddWithValue("@id", _uye.UyeId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                double puan = r.GetDouble(0);
                int row = dgvCeza.Rows.Add(
                    (puan >= 0 ? "+" : "") + puan.ToString("N1"),
                    r.GetString(1), r.GetString(2),
                    DateTime.Parse(r.GetString(3)).ToString("dd.MM.yyyy HH:mm")
                );
                dgvCeza.Rows[row].Cells[0].Style.ForeColor = puan >= 0 ? Color.Red : Color.Green;
            }
            tabCeza.Controls.Add(dgvCeza);

            // İade butonu (aktif ödüncü varsa kullanılabilir)
            var btnIade = new Button
            {
                Text = "📥 Seçili Kitabı İade Et",
                BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Size = new Size(175, 32),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold), Dock = DockStyle.Bottom, Cursor = Cursors.Hand
            };
            btnIade.FlatAppearance.BorderSize = 0;
            btnIade.Click += (s, e) => IadeEt(dgvOdunc, islemler);
            tabOdunc.Controls.Add(btnIade);

            this.Controls.Add(sag);
            this.Controls.Add(sol);
        }

        private void IadeEt(DataGridView dgv, System.Collections.Generic.List<OduncIslem> islemler)
        {
            if (dgv.SelectedRows.Count == 0) { MessageBox.Show("Lütfen bir satır seçin."); return; }
            int idx = dgv.SelectedRows[0].Index;
            if (idx >= islemler.Count) return;
            var islem = islemler[idx];
            if (islem.Durum != "Ödünçte") { MessageBox.Show("Bu kitap zaten iade edilmiş."); return; }

            double ceza = DB.OduncIadeEt(islem.IslemId, DateTime.Today);
            string msg = ceza > 0 ? $"İade tamamlandı.\n⚠️ Gecikme cezası: {ceza:N2} ₺" : "İade tamamlandı. Ceza yok.";
            MessageBox.Show(msg, "İade", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private DataGridView MakeDgv()
        {
            var dgv = new DataGridView
            {
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                RowHeadersVisible = false, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false, ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9f), ColumnHeadersHeight = 38,
                RowTemplate = { Height = 35 }, GridColor = Color.FromArgb(230, 235, 240),
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                EnableHeadersVisualStyles = false
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 82, 118);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 230, 250);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            return dgv;
        }

        private void AddInfo(Panel panel, string text, Font font, Color color, int y)
        {
            panel.Controls.Add(new Label { Text = text, Font = font, ForeColor = color, AutoSize = false, Size = new Size(240, 22), Location = new Point(20, y), BackColor = Color.Transparent });
        }

        private void AddInfoBox(Panel panel, string title, string value, int y, Color color)
        {
            var box = new Panel { Size = new Size(240, 45), Location = new Point(20, y), BackColor = Color.FromArgb(40, 100, 140) };
            box.Controls.Add(new Label { Text = title, Font = new Font("Segoe UI", 7.5f), ForeColor = Color.FromArgb(180, 220, 255), AutoSize = true, Location = new Point(8, 5), BackColor = Color.Transparent });
            box.Controls.Add(new Label { Text = value, Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = color, AutoSize = true, Location = new Point(8, 20), BackColor = Color.Transparent });
            panel.Controls.Add(box);
        }
    }
}
