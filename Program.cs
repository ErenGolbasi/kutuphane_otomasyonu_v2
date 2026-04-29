using System;
using System.IO;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Veritabanı yolunu belirle
            // Uygulama ile aynı klasörde kutuphane_otomasyonu_v3.db aranır
            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            string dbPath = Path.Combine(exeDir, "kutuphane_otomasyonu_v3.db");

            if (!File.Exists(dbPath))
            {
                // Alternatif: Documents klasörüne bak
                string docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                string altPath = Path.Combine(docs, "kutuphane_otomasyonu_v3.db");
                if (File.Exists(altPath))
                {
                    dbPath = altPath;
                }
                else
                {
                    // Kullanıcıdan seçtir
                    using var dlg = new OpenFileDialog
                    {
                        Title = "Kütüphane Veritabanı Dosyasını Seçin",
                        Filter = "SQLite Veritabanı (*.db)|*.db|Tüm Dosyalar (*.*)|*.*",
                        FileName = "kutuphane_otomasyonu_v3.db"
                    };
                    if (dlg.ShowDialog() == DialogResult.OK)
                        dbPath = dlg.FileName;
                    else
                    {
                        MessageBox.Show(
                            "Veritabanı dosyası bulunamadı.\nUygulama kapatılıyor.",
                            "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }

            try
            {
                DB.Initialize(dbPath);
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Uygulama başlatılırken hata oluştu:\n{ex.Message}",
                    "Kritik Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
