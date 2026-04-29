using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace KutuphaneOtomasyonu
{
    public class MainForm : Form
    {
        private TabControl tabControl = null!;
        private TabPage tabDashboard = null!, tabUyeler = null!, tabKitaplar = null!, tabOdunc = null!;

        // Dashboard labels
        private Label lblToplamUye = null!, lblAktifUye = null!, lblToplamKitap = null!;
        private Label lblOduncteki = null!, lblGunlukIslem = null!, lblToplamCeza = null!;

        // Üyeler tab
        private UyelerPanel uyelerPanel = null!;
        // Kitaplar tab
        private KitaplarPanel kitaplarPanel = null!;
        // Ödünç tab
        private OduncPanel oduncPanel = null!;

        public MainForm()
        {
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = "📚 Kütüphane Otomasyon Sistemi";
            this.Size = new Size(1200, 800);
            this.MinimumSize = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9f);

            // Üst başlık
            var header = new Panel { Height = 60, Dock = DockStyle.Top, BackColor = Color.FromArgb(26, 82, 118) };
            var lblTitle = new Label
            {
                Text = "📚  Kütüphane Otomasyon Sistemi",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                AutoSize = true, Location = new Point(20, 15)
            };
            var lblDate = new Label
            {
                Text = DateTime.Now.ToString("dddd, dd MMMM yyyy", new System.Globalization.CultureInfo("tr-TR")),
                ForeColor = Color.FromArgb(200, 230, 255),
                Font = new Font("Segoe UI", 9f), AutoSize = true
            };
            lblDate.Location = new Point(header.Width - lblDate.Width - 20, 22);
            lblDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            header.Controls.AddRange(new Control[] { lblTitle, lblDate });

            // Tab Control
            tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10f),
                Padding = new Point(15, 5)
            };
            tabDashboard = new TabPage("  🏠 Ana Sayfa  ");
            tabUyeler = new TabPage("  👤 Üyeler  ");
            tabKitaplar = new TabPage("  📖 Kitaplar  ");
            tabOdunc = new TabPage("  🔄 Ödünç İşlemleri  ");

            tabControl.TabPages.AddRange(new[] { tabDashboard, tabUyeler, tabKitaplar, tabOdunc });

            BuildDashboard();

            uyelerPanel = new UyelerPanel();
            uyelerPanel.Dock = DockStyle.Fill;
            tabUyeler.Controls.Add(uyelerPanel);

            kitaplarPanel = new KitaplarPanel();
            kitaplarPanel.Dock = DockStyle.Fill;
            tabKitaplar.Controls.Add(kitaplarPanel);

            oduncPanel = new OduncPanel();
            oduncPanel.Dock = DockStyle.Fill;
            tabOdunc.Controls.Add(oduncPanel);

            tabControl.SelectedIndexChanged += (s, e) =>
            {
                if (tabControl.SelectedTab == tabDashboard) RefreshDashboard();
                else if (tabControl.SelectedTab == tabUyeler) uyelerPanel.Refresh();
                else if (tabControl.SelectedTab == tabKitaplar) kitaplarPanel.RefreshData();
                else if (tabControl.SelectedTab == tabOdunc) oduncPanel.RefreshData();
            };

            this.Controls.Add(tabControl);
            this.Controls.Add(header);

            RefreshDashboard();
        }

        private void BuildDashboard()
        {
            tabDashboard.BackColor = Color.FromArgb(245, 247, 250);
            tabDashboard.Padding = new Padding(20);

            var lblHos = new Label
            {
                Text = "Hoş Geldiniz! Kütüphane istatistikleriniz aşağıda özetlenmiştir.",
                Font = new Font("Segoe UI", 11f),
                ForeColor = Color.FromArgb(80, 80, 80),
                AutoSize = true, Location = new Point(20, 20)
            };

            var cardPanel = new FlowLayoutPanel
            {
                Location = new Point(20, 60),
                Size = new Size(1100, 220),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            var cards = new (string Title, string Icon, Color Color, Label Ref)[]
            {
                ("Toplam Üye", "👤", Color.FromArgb(52, 152, 219), lblToplamUye = new Label()),
                ("Aktif Üye", "✅", Color.FromArgb(46, 204, 113), lblAktifUye = new Label()),
                ("Toplam Kitap", "📚", Color.FromArgb(155, 89, 182), lblToplamKitap = new Label()),
                ("Ödünçte", "🔄", Color.FromArgb(230, 126, 34), lblOduncteki = new Label()),
                ("Bugünkü İşlem", "📋", Color.FromArgb(26, 188, 156), lblGunlukIslem = new Label()),
                ("Toplam Ceza (₺)", "⚠️", Color.FromArgb(231, 76, 60), lblToplamCeza = new Label()),
            };

            foreach (var (title, icon, color, lbl) in cards)
            {
                var card = new Panel
                {
                    Size = new Size(160, 180),
                    BackColor = color,
                    Margin = new Padding(0, 0, 15, 0)
                };
                card.Paint += (s, e) =>
                {
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    using var path = RoundedRect(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 12);
                    e.Graphics.FillPath(new SolidBrush(color), path);
                };

                var iconLbl = new Label { Text = icon, Font = new Font("Segoe UI Emoji", 28f), AutoSize = false, Size = new Size(160, 60), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, ForeColor = Color.White, Location = new Point(0, 15) };
                lbl.Text = "—"; lbl.Font = new Font("Segoe UI", 22f, FontStyle.Bold); lbl.AutoSize = false; lbl.Size = new Size(160, 50); lbl.TextAlign = ContentAlignment.MiddleCenter; lbl.BackColor = Color.Transparent; lbl.ForeColor = Color.White; lbl.Location = new Point(0, 75);
                var titleLbl = new Label { Text = title, Font = new Font("Segoe UI", 8.5f), AutoSize = false, Size = new Size(160, 30), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, ForeColor = Color.FromArgb(220, 255, 255), Location = new Point(0, 140) };
                card.Controls.AddRange(new Control[] { iconLbl, lbl, titleLbl });
                cardPanel.Controls.Add(card);
            }

            // Son işlemler başlığı
            var lblSon = new Label
            {
                Text = "📋 Son Ödünç İşlemleri",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 60, 80),
                AutoSize = true
            };
            lblSon.Location = new Point(20, 295);

            var btnRefresh = new Button
            {
                Text = "🔄 Yenile",
                Font = new Font("Segoe UI", 9f),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(90, 28),
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Location = new Point(160, 292);
            btnRefresh.Click += (s, e) => RefreshDashboard();

            tabDashboard.Controls.AddRange(new Control[] { lblHos, cardPanel, lblSon, btnRefresh });
        }

        private System.Drawing.Drawing2D.GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, radius * 2, radius * 2, 180, 90);
            path.AddArc(bounds.Right - radius * 2, bounds.Y, radius * 2, radius * 2, 270, 90);
            path.AddArc(bounds.Right - radius * 2, bounds.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
            path.CloseFigure();
            return path;
        }

        public void RefreshDashboard()
        {
            try
            {
                var (toplamUye, aktifUye, toplamKitap, oduncteki, gunluk, toplamCeza) = DB.GetIstatistikler();
                lblToplamUye.Text = toplamUye.ToString();
                lblAktifUye.Text = aktifUye.ToString();
                lblToplamKitap.Text = toplamKitap.ToString();
                lblOduncteki.Text = oduncteki.ToString();
                lblGunlukIslem.Text = gunluk.ToString();
                lblToplamCeza.Text = $"{toplamCeza:N0}₺";
            }
            catch (Exception ex)
            {
                MessageBox.Show("İstatistik yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
