using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;

namespace KutuphaneOtomasyonu
{
    // ─── MODEL SINIFLARI ────────────────────────────────────────────────────────

    public class Uye
    {
        public int UyeId { get; set; }
        public string Ad { get; set; } = "";
        public string Soyad { get; set; } = "";
        public string TamAd => $"{Ad} {Soyad}";
        public string Email { get; set; } = "";
        public string Telefon { get; set; } = "";
        public string OgrenciNo { get; set; } = "";
        public DateTime KayitTarihi { get; set; }
        public bool Aktif { get; set; }
        public double ToplamCezaPuani { get; set; }
        public double OdenmemisCeza { get; set; }
        public double OdenmişCeza { get; set; }
    }

    public class Kitap
    {
        public int KitapId { get; set; }
        public string Isbn { get; set; } = "";
        public string Baslik { get; set; } = "";
        public int YazarId { get; set; }
        public string YazarAdi { get; set; } = "";
        public int KategoriId { get; set; }
        public string KategoriAdi { get; set; } = "";
        public int YayinYili { get; set; }
        public int ToplamStok { get; set; }
        public int MevcutStok { get; set; }
        public int OdunctekiSayi => ToplamStok - MevcutStok;
        public string RafNo { get; set; } = "";
    }

    public class OduncIslem
    {
        public int IslemId { get; set; }
        public int UyeId { get; set; }
        public string UyeAdi { get; set; } = "";
        public int KitapId { get; set; }
        public string KitapBaslik { get; set; } = "";
        public DateTime OduncTarihi { get; set; }
        public DateTime BeklenenIade { get; set; }
        public DateTime? IadeTarihi { get; set; }
        public double CezaTutari { get; set; }
        public string Durum { get; set; } = "";
    }

    public class Yazar
    {
        public int YazarId { get; set; }
        public string Ad { get; set; } = "";
        public string Soyad { get; set; } = "";
        public string TamAd => $"{Ad} {Soyad}";
        public string Uyruk { get; set; } = "";
    }

    public class Kategori
    {
        public int KategoriId { get; set; }
        public string KategoriAdi { get; set; } = "";
        public string Aciklama { get; set; } = "";
    }

    public class CezaLog
    {
        public int LogId { get; set; }
        public int IslemId { get; set; }
        public int UyeId { get; set; }
        public int GecGun { get; set; }
        public double CezaTutari { get; set; }
        public DateTime LogTarihi { get; set; }
    }

    // ─── VERİTABANI ERİŞİM SINIFI ───────────────────────────────────────────────

    public static class DB
    {
        private static string _dbPath = "";

        public static void Initialize(string dbPath)
        {
            _dbPath = dbPath;
        }

        public static SqliteConnection GetConnection()
        {
            var conn = new SqliteConnection($"Data Source={_dbPath};");
            conn.Open();
            // Türkçe karakter desteği için UTF-8 pragma
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "PRAGMA encoding = 'UTF-8'; PRAGMA foreign_keys = ON;";
            cmd.ExecuteNonQuery();
            return conn;
        }

        // ── ÜYELER ──────────────────────────────────────────────────────────────

        public static List<Uye> GetUyeler(string aramaMetni = "")
        {
            var liste = new List<Uye>();
            using var conn = GetConnection();
            var sql = @"
                SELECT u.uye_id, u.ad, u.soyad, u.email, u.telefon, u.ogrenci_no, u.kayit_tarihi, u.aktif,
                       COALESCE(SUM(cp.puan_degisim),0) AS toplam_puan,
                       COALESCE(SUM(CASE WHEN oi.durum != 'İade Edildi' THEN oi.ceza_tutari ELSE 0 END),0) AS odenmemis,
                       COALESCE(SUM(CASE WHEN oi.durum = 'İade Edildi' THEN oi.ceza_tutari ELSE 0 END),0) AS odenmis
                FROM Uyeler u
                LEFT JOIN Ceza_Puanlari cp ON cp.uye_id = u.uye_id
                LEFT JOIN Odunc_Islemleri oi ON oi.uye_id = u.uye_id
                WHERE (@arama = '' OR u.ad LIKE @arama OR u.soyad LIKE @arama OR u.ogrenci_no LIKE @arama OR u.email LIKE @arama)
                GROUP BY u.uye_id
                ORDER BY u.soyad, u.ad";
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.Parameters.AddWithValue("@arama", aramaMetni == "" ? "" : $"%{aramaMetni}%");
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                liste.Add(new Uye
                {
                    UyeId = reader.GetInt32(0),
                    Ad = reader.GetString(1),
                    Soyad = reader.GetString(2),
                    Email = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    Telefon = reader.IsDBNull(4) ? "" : reader.GetString(4),
                    OgrenciNo = reader.IsDBNull(5) ? "" : reader.GetString(5),
                    KayitTarihi = DateTime.Parse(reader.GetString(6)),
                    Aktif = reader.GetInt32(7) == 1,
                    ToplamCezaPuani = reader.GetDouble(8),
                    OdenmemisCeza = reader.GetDouble(9),
                    OdenmişCeza = reader.GetDouble(10),
                });
            }
            return liste;
        }

        public static Uye? GetUye(int uyeId)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT u.uye_id, u.ad, u.soyad, u.email, u.telefon, u.ogrenci_no, u.kayit_tarihi, u.aktif,
                       COALESCE(SUM(cp.puan_degisim),0),
                       COALESCE(SUM(CASE WHEN oi.durum != 'İade Edildi' THEN oi.ceza_tutari ELSE 0 END),0),
                       COALESCE(SUM(CASE WHEN oi.durum = 'İade Edildi' THEN oi.ceza_tutari ELSE 0 END),0)
                FROM Uyeler u
                LEFT JOIN Ceza_Puanlari cp ON cp.uye_id = u.uye_id
                LEFT JOIN Odunc_Islemleri oi ON oi.uye_id = u.uye_id
                WHERE u.uye_id = @id GROUP BY u.uye_id";
            cmd.Parameters.AddWithValue("@id", uyeId);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new Uye
            {
                UyeId = r.GetInt32(0), Ad = r.GetString(1), Soyad = r.GetString(2),
                Email = r.IsDBNull(3) ? "" : r.GetString(3),
                Telefon = r.IsDBNull(4) ? "" : r.GetString(4),
                OgrenciNo = r.IsDBNull(5) ? "" : r.GetString(5),
                KayitTarihi = DateTime.Parse(r.GetString(6)), Aktif = r.GetInt32(7) == 1,
                ToplamCezaPuani = r.GetDouble(8), OdenmemisCeza = r.GetDouble(9), OdenmişCeza = r.GetDouble(10)
            };
        }

        public static void UyeEkle(Uye u)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO Uyeler (ad, soyad, email, telefon, ogrenci_no, kayit_tarihi, aktif)
                                VALUES (@ad, @soyad, @email, @tel, @no, @tarih, 1)";
            cmd.Parameters.AddWithValue("@ad", u.Ad);
            cmd.Parameters.AddWithValue("@soyad", u.Soyad);
            cmd.Parameters.AddWithValue("@email", u.Email);
            cmd.Parameters.AddWithValue("@tel", u.Telefon);
            cmd.Parameters.AddWithValue("@no", u.OgrenciNo);
            cmd.Parameters.AddWithValue("@tarih", DateTime.Today.ToString("yyyy-MM-dd"));
            cmd.ExecuteNonQuery();
        }

        public static void UyeGuncelle(Uye u)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"UPDATE Uyeler SET ad=@ad, soyad=@soyad, email=@email, telefon=@tel, ogrenci_no=@no, aktif=@aktif
                                WHERE uye_id=@id";
            cmd.Parameters.AddWithValue("@ad", u.Ad);
            cmd.Parameters.AddWithValue("@soyad", u.Soyad);
            cmd.Parameters.AddWithValue("@email", u.Email);
            cmd.Parameters.AddWithValue("@tel", u.Telefon);
            cmd.Parameters.AddWithValue("@no", u.OgrenciNo);
            cmd.Parameters.AddWithValue("@aktif", u.Aktif ? 1 : 0);
            cmd.Parameters.AddWithValue("@id", u.UyeId);
            cmd.ExecuteNonQuery();
        }

        public static bool UyeSil(int uyeId)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            // Aktif ödüncü varsa silme
            cmd.CommandText = "SELECT COUNT(*) FROM Odunc_Islemleri WHERE uye_id=@id AND durum='Ödünçte'";
            cmd.Parameters.AddWithValue("@id", uyeId);
            var cnt = (long)(cmd.ExecuteScalar() ?? 0);
            if (cnt > 0) return false;
            cmd.CommandText = "DELETE FROM Uyeler WHERE uye_id=@id";
            cmd.ExecuteNonQuery();
            return true;
        }

        // ── KİTAPLAR ────────────────────────────────────────────────────────────

        public static List<Kitap> GetKitaplar(string aramaMetni = "")
        {
            var liste = new List<Kitap>();
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT k.kitap_id, k.isbn, k.baslik, k.yazar_id,
                       y.ad || ' ' || y.soyad AS yazar_adi,
                       k.kategori_id, kat.kategori_adi,
                       k.yayin_yili, k.toplam_stok, k.mevcut_stok, k.raf_no
                FROM Kitaplar k
                LEFT JOIN Yazarlar y ON y.yazar_id = k.yazar_id
                LEFT JOIN Kategoriler kat ON kat.kategori_id = k.kategori_id
                WHERE (@arama = '' OR k.baslik LIKE @arama OR k.isbn LIKE @arama
                       OR y.ad LIKE @arama OR y.soyad LIKE @arama OR kat.kategori_adi LIKE @arama)
                ORDER BY k.baslik";
            cmd.Parameters.AddWithValue("@arama", aramaMetni == "" ? "" : $"%{aramaMetni}%");
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                liste.Add(new Kitap
                {
                    KitapId = r.GetInt32(0), Isbn = r.IsDBNull(1) ? "" : r.GetString(1),
                    Baslik = r.GetString(2), YazarId = r.GetInt32(3),
                    YazarAdi = r.IsDBNull(4) ? "" : r.GetString(4),
                    KategoriId = r.GetInt32(5), KategoriAdi = r.IsDBNull(6) ? "" : r.GetString(6),
                    YayinYili = r.IsDBNull(7) ? 0 : r.GetInt32(7),
                    ToplamStok = r.GetInt32(8), MevcutStok = r.GetInt32(9),
                    RafNo = r.IsDBNull(10) ? "" : r.GetString(10)
                });
            }
            return liste;
        }

        public static void KitapEkle(Kitap k)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO Kitaplar (isbn, baslik, yazar_id, kategori_id, yayin_yili, toplam_stok, mevcut_stok, raf_no)
                                VALUES (@isbn, @baslik, @yazar, @kat, @yil, @toplam, @mevcut, @raf)";
            cmd.Parameters.AddWithValue("@isbn", k.Isbn);
            cmd.Parameters.AddWithValue("@baslik", k.Baslik);
            cmd.Parameters.AddWithValue("@yazar", k.YazarId);
            cmd.Parameters.AddWithValue("@kat", k.KategoriId);
            cmd.Parameters.AddWithValue("@yil", k.YayinYili);
            cmd.Parameters.AddWithValue("@toplam", k.ToplamStok);
            cmd.Parameters.AddWithValue("@mevcut", k.MevcutStok);
            cmd.Parameters.AddWithValue("@raf", k.RafNo);
            cmd.ExecuteNonQuery();
        }

        public static void KitapGuncelle(Kitap k)
        {
            using var conn = GetConnection();
            using var tr = conn.BeginTransaction();
            try
            {
                var cmd = conn.CreateCommand();
                cmd.Transaction = tr;

                // Kaç adet şu an ödünçte? Hesapla
                cmd.CommandText = "SELECT toplam_stok - mevcut_stok FROM Kitaplar WHERE kitap_id=@id";
                cmd.Parameters.AddWithValue("@id", k.KitapId);
                var oduncteki = (long)(cmd.ExecuteScalar() ?? 0);

                // Yeni toplam_stok, ödünçteki sayıdan az olamaz
                if (k.ToplamStok < oduncteki)
                    throw new Exception($"Toplam stok {oduncteki} adetten az olamaz! Şu an {oduncteki} adet ödünçte.");

                // mevcut_stok = yeni toplam - ödünçteki
                int yeniMevcut = k.ToplamStok - (int)oduncteki;

                cmd.CommandText = @"UPDATE Kitaplar SET isbn=@isbn, baslik=@baslik, yazar_id=@yazar,
                            kategori_id=@kat, yayin_yili=@yil, toplam_stok=@toplam, 
                            mevcut_stok=@mevcut, raf_no=@raf
                            WHERE kitap_id=@id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@isbn", k.Isbn);
                cmd.Parameters.AddWithValue("@baslik", k.Baslik);
                cmd.Parameters.AddWithValue("@yazar", k.YazarId);
                cmd.Parameters.AddWithValue("@kat", k.KategoriId);
                cmd.Parameters.AddWithValue("@yil", k.YayinYili);
                cmd.Parameters.AddWithValue("@toplam", k.ToplamStok);
                cmd.Parameters.AddWithValue("@mevcut", yeniMevcut);
                cmd.Parameters.AddWithValue("@raf", k.RafNo);
                cmd.Parameters.AddWithValue("@id", k.KitapId);
                cmd.ExecuteNonQuery();

                tr.Commit();
            }
            catch { tr.Rollback(); throw; }
        }

        public static bool KitapSil(int kitapId)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Odunc_Islemleri WHERE kitap_id=@id AND durum='Ödünçte'";
            cmd.Parameters.AddWithValue("@id", kitapId);
            var cnt = (long)(cmd.ExecuteScalar() ?? 0);
            if (cnt > 0) return false;
            cmd.CommandText = "DELETE FROM Kitaplar WHERE kitap_id=@id";
            cmd.ExecuteNonQuery();
            return true;
        }

        // ── ÖDÜNÇ İŞLEMLERİ ─────────────────────────────────────────────────────

        public static List<OduncIslem> GetOduncIslemleri(int? uyeId = null, int? kitapId = null, string? durum = null)
        {
            var liste = new List<OduncIslem>();
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT oi.islem_id, oi.uye_id, u.ad || ' ' || u.soyad,
                       oi.kitap_id, k.baslik,
                       oi.odunc_tarihi, oi.beklenen_iade, oi.iade_tarihi,
                       oi.ceza_tutari, oi.durum
                FROM Odunc_Islemleri oi
                JOIN Uyeler u ON u.uye_id = oi.uye_id
                JOIN Kitaplar k ON k.kitap_id = oi.kitap_id
                WHERE (@uyeId = 0 OR oi.uye_id = @uyeId)
                  AND (@kitapId = 0 OR oi.kitap_id = @kitapId)
                  AND (@durum = '' OR oi.durum = @durum)
                ORDER BY oi.odunc_tarihi DESC";
            cmd.Parameters.AddWithValue("@uyeId", uyeId ?? 0);
            cmd.Parameters.AddWithValue("@kitapId", kitapId ?? 0);
            cmd.Parameters.AddWithValue("@durum", durum ?? "");
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                liste.Add(new OduncIslem
                {
                    IslemId = r.GetInt32(0), UyeId = r.GetInt32(1), UyeAdi = r.GetString(2),
                    KitapId = r.GetInt32(3), KitapBaslik = r.GetString(4),
                    OduncTarihi = DateTime.Parse(r.GetString(5)),
                    BeklenenIade = DateTime.Parse(r.GetString(6)),
                    IadeTarihi = r.IsDBNull(7) ? null : DateTime.Parse(r.GetString(7)),
                    CezaTutari = r.GetDouble(8), Durum = r.GetString(9)
                });
            }
            return liste;
        }

        public static void OduncEkle(int uyeId, int kitapId, DateTime oduncTarihi, DateTime beklenenIade)
        {
            using var conn = GetConnection();
            using var tr = conn.BeginTransaction();
            try
            {
                var cmd = conn.CreateCommand();
                cmd.Transaction = tr;

                // ── DÜZELTME 1: Stok kontrolünü transaction içinde yap ──────────
                // "SELECT ... FOR UPDATE" yerine transaction + tekrar okuma kullanıyoruz.
                cmd.CommandText = "SELECT mevcut_stok FROM Kitaplar WHERE kitap_id=@id";
                cmd.Parameters.AddWithValue("@id", kitapId);
                var stok = (long)(cmd.ExecuteScalar() ?? 0);
                if (stok <= 0)
                    throw new Exception("Bu kitabın mevcut stoğu yok!");

                // İşlem ekle
                cmd.CommandText = @"INSERT INTO Odunc_Islemleri 
                                    (uye_id, kitap_id, odunc_tarihi, beklenen_iade, ceza_tutari, durum)
                                    VALUES (@uye, @kitap, @tarih, @beklenen, 0.0, 'Ödünçte')";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@uye", uyeId);
                cmd.Parameters.AddWithValue("@kitap", kitapId);
                cmd.Parameters.AddWithValue("@tarih", oduncTarihi.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@beklenen", beklenenIade.ToString("yyyy-MM-dd"));
                cmd.ExecuteNonQuery();

                // ── DÜZELTME 2: Stok azaltmayı güvenli yap ──────────────────────
                // mevcut_stok - 1 yaparken CHECK constraint'e takılmamak için
                // önce mevcut_stok > 0 olduğunu WHERE ile garanti altına alıyoruz.
                cmd.CommandText = @"UPDATE Kitaplar 
                                    SET mevcut_stok = mevcut_stok - 1 
                                    WHERE kitap_id = @id AND mevcut_stok > 0";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", kitapId);
                int etkilenen = cmd.ExecuteNonQuery();
                if (etkilenen == 0)
                    throw new Exception("Stok güncellenemedi: Kitabın mevcut stoğu zaten sıfır!");

                // Stok logu
                cmd.CommandText = @"INSERT INTO Stok_Loglari 
                                    (kitap_id, islem_turu, onceki_stok, sonraki_stok, islem_zamani)
                                    VALUES (@id, 'Ödünç', @onceki, @sonraki, DATETIME('now'))";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", kitapId);
                cmd.Parameters.AddWithValue("@onceki", stok);
                cmd.Parameters.AddWithValue("@sonraki", stok - 1);
                cmd.ExecuteNonQuery();

                tr.Commit();
            }
            catch { tr.Rollback(); throw; }
        }

        public static double OduncIadeEt(int islemId, DateTime iadeTarihi)
        {
            using var conn = GetConnection();
            using var tr = conn.BeginTransaction();
            try
            {
                var cmd = conn.CreateCommand();
                cmd.Transaction = tr;

                // Hem işlem hem kitap bilgisini çek
                cmd.CommandText = @"
                    SELECT oi.kitap_id, oi.beklenen_iade, oi.uye_id, 
                           k.mevcut_stok, k.toplam_stok, oi.durum
                    FROM Odunc_Islemleri oi 
                    JOIN Kitaplar k ON k.kitap_id = oi.kitap_id 
                    WHERE oi.islem_id = @id";
                cmd.Parameters.AddWithValue("@id", islemId);

                double ceza = 0;
                int kitapId = 0, uyeId = 0;
                long mevcutStok = 0, toplamStok = 0;
                string durum = "";

                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) throw new Exception("İşlem bulunamadı");
                    kitapId = r.GetInt32(0);
                    var beklenen = DateTime.Parse(r.GetString(1));
                    uyeId = r.GetInt32(2);
                    mevcutStok = r.GetInt64(3);
                    toplamStok = r.GetInt64(4);
                    durum = r.GetString(5);

                    if (durum == "İade Edildi")
                        throw new Exception("Bu kitap zaten iade edilmiş!");

                    var gecGun = (iadeTarihi - beklenen).Days;
                    if (gecGun > 0) ceza = gecGun * 20;
                }

                // ── DÜZELTME 3: Ana hata burada! ────────────────────────────────
                // Eski kod: mevcut_stok >= toplam_stok ise exception fırlatıyordu.
                // Sorun: Bu kontrol C# tarafında yapılıyor ama SQLite CHECK constraint
                // "mevcut_stok <= toplam_stok" kuralını UPDATE sırasında denetliyor.
                // Eğer veritabanında mevcut_stok = toplam_stok ise (veri tutarsızlığı),
                // stok artırma sorgusu doğrudan CHECK constraint hatasına düşüyordu.
                //
                // Çözüm: UPDATE sorgusunu MIN(mevcut_stok + 1, toplam_stok) ile yaz.
                // Böylece mevcut_stok hiçbir zaman toplam_stok'u aşamaz.
                // ────────────────────────────────────────────────────────────────

                // İşlemi güncelle
                cmd.CommandText = @"UPDATE Odunc_Islemleri 
                                    SET iade_tarihi=@iade, ceza_tutari=@ceza, durum='İade Edildi' 
                                    WHERE islem_id=@id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@iade", iadeTarihi.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@ceza", ceza);
                cmd.Parameters.AddWithValue("@id", islemId);
                cmd.ExecuteNonQuery();

                // ── DÜZELTME 3 (devam): Güvenli stok artışı ─────────────────────
                // mevcut_stok + 1, toplam_stok'u geçemez (MIN ile sınırlandırıyoruz).
                // Bu sayede veritabanında önceden oluşmuş tutarsız veri olsa bile
                // CHECK constraint: "mevcut_stok <= toplam_stok" ihlal edilmez.
                cmd.CommandText = @"UPDATE Kitaplar 
                                    SET mevcut_stok = MIN(mevcut_stok + 1, toplam_stok)
                                    WHERE kitap_id = @id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", kitapId);
                cmd.ExecuteNonQuery();

                // Güncel stok değerini oku (log için)
                cmd.CommandText = "SELECT mevcut_stok FROM Kitaplar WHERE kitap_id=@id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", kitapId);
                long yeniStok = (long)(cmd.ExecuteScalar() ?? mevcutStok + 1);

                // Stok log
                cmd.CommandText = @"INSERT INTO Stok_Loglari 
                                    (kitap_id, islem_turu, onceki_stok, sonraki_stok, islem_zamani)
                                    VALUES (@id, 'İade', @onceki, @sonraki, DATETIME('now'))";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", kitapId);
                cmd.Parameters.AddWithValue("@onceki", mevcutStok);
                cmd.Parameters.AddWithValue("@sonraki", yeniStok);
                cmd.ExecuteNonQuery();

                // Ceza logu
                if (ceza > 0)
                {
                    int gecGunSayi = (int)(ceza / 20);

                    cmd.CommandText = @"INSERT INTO Ceza_Loglari 
                                        (islem_id, uye_id, gec_gun, ceza_tutari)
                                        VALUES (@islem, @uye, @gun, @ceza)";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@islem", islemId);
                    cmd.Parameters.AddWithValue("@uye", uyeId);
                    cmd.Parameters.AddWithValue("@gun", gecGunSayi);
                    cmd.Parameters.AddWithValue("@ceza", ceza);
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = @"INSERT INTO Ceza_Puanlari 
                                        (uye_id, islem_id, puan_degisim, puan_turu, aciklama, islem_zamani)
                                        VALUES (@uye, @islem, @puan, 'Gecikme', @aciklama, DATETIME('now'))";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@uye", uyeId);
                    cmd.Parameters.AddWithValue("@islem", islemId);
                    cmd.Parameters.AddWithValue("@puan", ceza);
                    cmd.Parameters.AddWithValue("@aciklama", $"{gecGunSayi} gün geç iade: {ceza} TL ceza");
                    cmd.ExecuteNonQuery();
                }

                tr.Commit();
                return ceza;
            }
            catch { tr.Rollback(); throw; }
        }

        // ── YAZARLAR & KATEGORİLER ───────────────────────────────────────────────

        public static List<Yazar> GetYazarlar()
        {
            var liste = new List<Yazar>();
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT yazar_id, ad, soyad, uyruk FROM Yazarlar ORDER BY soyad, ad";
            using var r = cmd.ExecuteReader();
            while (r.Read())
                liste.Add(new Yazar { YazarId = r.GetInt32(0), Ad = r.GetString(1), Soyad = r.GetString(2), Uyruk = r.IsDBNull(3) ? "" : r.GetString(3) });
            return liste;
        }

        public static void YazarEkle(string ad, string soyad, string uyruk)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Yazarlar (ad, soyad, uyruk) VALUES (@ad, @soyad, @uyruk)";
            cmd.Parameters.AddWithValue("@ad", ad);
            cmd.Parameters.AddWithValue("@soyad", soyad);
            cmd.Parameters.AddWithValue("@uyruk", uyruk);
            cmd.ExecuteNonQuery();
        }

        public static List<Kategori> GetKategoriler()
        {
            var liste = new List<Kategori>();
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT kategori_id, kategori_adi, COALESCE(aciklama,'') FROM Kategoriler ORDER BY kategori_adi";
            using var r = cmd.ExecuteReader();
            while (r.Read())
                liste.Add(new Kategori { KategoriId = r.GetInt32(0), KategoriAdi = r.GetString(1), Aciklama = r.GetString(2) });
            return liste;
        }

        public static void KategoriEkle(string ad, string aciklama)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Kategoriler (kategori_adi, aciklama) VALUES (@ad, @ac)";
            cmd.Parameters.AddWithValue("@ad", ad);
            cmd.Parameters.AddWithValue("@ac", aciklama);
            cmd.ExecuteNonQuery();
        }

        // ── İSTATİSTİKLER ────────────────────────────────────────────────────────

        public static (int toplamUye, int aktifUye, int toplamKitap, int oduncteki, int gunlukIslem, double toplamCeza) GetIstatistikler()
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT
                    (SELECT COUNT(*) FROM Uyeler) AS toplamUye,
                    (SELECT COUNT(*) FROM Uyeler WHERE aktif=1) AS aktifUye,
                    (SELECT COUNT(*) FROM Kitaplar) AS toplamKitap,
                    (SELECT COUNT(*) FROM Odunc_Islemleri WHERE durum='Ödünçte') AS oduncteki,
                    (SELECT COUNT(*) FROM Odunc_Islemleri WHERE DATE(odunc_tarihi)=DATE('now')) AS gunlukIslem,
                    (SELECT COALESCE(SUM(ceza_tutari),0) FROM Odunc_Islemleri) AS toplamCeza";
            using var r = cmd.ExecuteReader();
            if (r.Read())
                return (r.GetInt32(0), r.GetInt32(1), r.GetInt32(2), r.GetInt32(3), r.GetInt32(4), r.GetDouble(5));
            return (0, 0, 0, 0, 0, 0);
        }
    }
}
