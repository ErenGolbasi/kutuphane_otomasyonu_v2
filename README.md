# 📚 Kütüphane Otomasyon Sistemi
### Kullanım Kılavuzu ve Kurulum Talimatları

---

## İÇİNDEKİLER
1. [Gereksinimler](#gereksinimler)
2. [Kurulum Adımları](#kurulum-adımları)
3. [EXE Haline Getirme](#exe-haline-getirme)
4. [Uygulama Özellikleri](#uygulama-özellikleri)
5. [Ekran Açıklamaları](#ekran-açıklamaları)
6. [Veritabanı Yapısı](#veritabanı-yapısı)

---

## GEREKSİNİMLER

| Gereksinim | Detay |
|---|---|
| **İşletim Sistemi** | Windows 10 veya Windows 11 (64-bit) |
| **.NET SDK** | .NET 8.0 veya üzeri |
| **Veritabanı** | `kutuphane_otomasyonu_v3.db` (SQLite) |

> **Not:** .NET SDK yalnızca derleme için gereklidir.
> "Single-file" olarak derlenmiş EXE'yi başka bilgisayarlarda .NET kurmadan çalıştırabilirsiniz.

---

## KURULUM ADIM ADIM

### Adım 1: .NET 8 SDK İndirme
1. Tarayıcınızda şu adrese gidin: **https://dotnet.microsoft.com/download**
2. **.NET 8.0 SDK** seçin → **Windows x64 Installer** indirin
3. İndirilen `.exe` dosyasını çalıştırıp kurulum talimatlarını izleyin
4. Kurulumdan sonra **Komut İstemi (cmd)** açıp şunu yazın:
   ```
   dotnet --version
   ```
   `8.0.xxx` şeklinde bir sürüm numarası görüyorsanız kurulum tamamdır.

### Adım 2: Proje Dosyalarını Yerleştirme
1. Teslim edilen ZIP dosyasını bir klasöre çıkartın, örneğin:
   ```
   C:\KutuphaneOtomasyonu\
   ```
2. Klasör içeriği şöyle görünmeli:
   ```
   C:\KutuphaneOtomasyonu\
   ├── KutuphaneOtomasyonu.csproj
   ├── Program.cs
   ├── MainForm.cs
   ├── Database.cs
   ├── UyelerPanel.cs
   ├── KitaplarPanel.cs
   ├── OduncPanel.cs
   ├── kutuphane_otomasyonu_v3.db   ← VERİTABANI DOSYASI
   └── DERLE.bat
   ```
3. **ÖNEMLİ:** `kutuphane_otomasyonu_v3.db` dosyasını bu klasöre kopyalayın!

---

## EXE HALİNE GETİRME (3 Yöntem)

### Yöntem A: DERLE.bat Kullanımı (En Kolay)
1. `DERLE.bat` dosyasına çift tıklayın
2. Komut penceresi açılacak ve derleme otomatik yapılacak
3. Tamamlandığında `publish\KutuphaneOtomasyonu.exe` oluşur
4. `publish\` klasörünü istediğiniz yere kopyalayabilirsiniz

### Yöntem B: Komut İstemi ile Manuel Derleme
Komut İstemi'ni proje klasöründe açın:
```cmd
# Tek büyük EXE (başka bilgisayarda .NET gerektirmez)
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish\

# Veritabanını kopyala
copy kutuphane_otomasyonu_v3.db publish\
```

### Yöntem C: Visual Studio 2022 ile Derleme
1. Visual Studio 2022'yi açın (Community sürümü ücretsiz)
2. `KutuphaneOtomasyonu.csproj` dosyasını açın
3. Menüden: **Build → Publish KutuphaneOtomasyonu**
4. Hedef: **Folder**, Platform: **win-x64**, Deployment mode: **Self-contained**
5. Publish tuşuna basın

---

## ÇALIŞTIRMA

```
publish\
├── KutuphaneOtomasyonu.exe    ← Bunu çift tıkla
└── kutuphane_otomasyonu_v3.db ← Bu aynı klasörde olmalı
```

**EXE ile .db dosyası HER ZAMAN aynı klasörde bulunmalıdır!**

Eğer .db dosyası farklı bir yerdeyse, uygulama başlangıçta bir dosya seçme penceresi açar.

---

## UYGULAMA ÖZELLİKLERİ

### 🏠 Ana Sayfa (Dashboard)
- Toplam üye ve aktif üye sayısı
- Toplam kitap sayısı
- Şu an ödünçte olan kitap sayısı
- Bugün yapılan işlem sayısı
- Toplam ceza tutarı (₺)

### 👤 Üyeler Modülü
| Özellik | Açıklama |
|---|---|
| **Üye Listesi** | Tüm üyeleri tablo halinde göster |
| **Arama** | Ad, soyad, e-posta, öğrenci numarasıyla ara |
| **Yeni Üye Ekle** | Yeni üye kaydı oluştur |
| **Düzenle** | Mevcut üye bilgilerini güncelle |
| **Sil** | Üyeyi sil (aktif ödüncü varsa silinemez) |
| **Detay Görüntüle** | Üyenin tüm ödünç geçmişi, ceza puanları, borç durumu |
| **İade Et** | Detay ekranından seçili kitabı iade al |

**Üye Detay Ekranında Görünenler:**
- Üyenin kişisel bilgileri (sol panel)
- Ceza puanı toplamı
- Ödenmemiş borç tutarı (₺)
- Ödenen ceza tutarı (₺)
- Tüm ödünç işlemleri (hangi kitabı ne zaman aldı, ne zaman teslim etti)
- Ceza puanı geçmişi (erken iade ödülü, gecikme cezası)

### 📖 Kitaplar Modülü
| Özellik | Açıklama |
|---|---|
| **Kitap Listesi** | ISBN, başlık, yazar, kategori, stok, raf bilgisi |
| **Stok Göstergesi** | 🟢 Var / 🟡 Az / 🔴 Tükendi renk kodlaması |
| **Ödünçte Sayısı** | Toplam - Mevcut = Ödünçteki kopya sayısı |
| **Yeni Kitap Ekle** | ISBN, başlık, yazar, kategori, yıl, stok, raf |
| **Yazar Ekle** | Kitap ekleme sırasında yeni yazar tanımla |
| **Kategori Ekle** | Kitap ekleme sırasında yeni kategori ekle |
| **Düzenle** | Kitap bilgilerini güncelle |
| **Sil** | Kitabı sil (ödünçteyse silinemez) |
| **Ödünç Geçmişi** | O kitabı kimler aldı, ne zaman iade etti |

### 🔄 Ödünç İşlemleri Modülü
| Özellik | Açıklama |
|---|---|
| **İşlem Listesi** | Tüm geçmiş ve aktif ödünç işlemleri |
| **Filtreleme** | Tümü / Ödünçte / İade Edildi |
| **Gecikme Uyarısı** | Kırmızı renk + ⚠️ simgesiyle gecikmeli kayıtlar |
| **Yeni Ödünç Ver** | Hangi kitabı hangi üyeye verdiğimizi kaydet |
| **İade Al** | Seçili işlemi iade et, ceza hesapla |

**Ceza Hesabı:**
- 1 gün gecikme = 1,00 ₺ ceza
- Ceza otomatik hesaplanır ve kaydedilir
- Ceza_Loglari ve Ceza_Puanlari tablolarına işlenir

---

## EKRAN AÇIKLAMALARI

### Renk Kodları
| Renk | Anlam |
|---|---|
| 🟢 Yeşil satır (Ödünç listesi) | Zamanında, sorun yok |
| 🔴 Kırmızı satır (Ödünç listesi) | Gecikmiş, iade süresi geçmiş |
| 🔴 Kırmızı metin (Kitap) | Stok = 0, ödünç verilemiyor |
| 🟡 Sarı metin (Kitap) | Stok düşük (1 adet kaldı) |
| ⚠️ Uyarı simgesi | Ceza var veya gecikme var |

### Klavye Kısayolları
| Tuş | İşlev |
|---|---|
| `Enter` | Arama yap |
| `Çift tıklama` | Detay görüntüle (Üyeler) |

---

## VERİTABANI YAPISI

Uygulama şu tablolara erişir:

| Tablo | Amaç |
|---|---|
| `Uyeler` | Üye bilgileri |
| `Kitaplar` | Kitap bilgileri, stok, raf |
| `Yazarlar` | Yazar adları |
| `Kategoriler` | Kitap kategorileri |
| `Odunc_Islemleri` | Ödünç ve iade kayıtları |
| `Stok_Loglari` | Stok hareketleri (otomatik) |
| `Ceza_Loglari` | Gecikme cezaları (otomatik) |
| `Ceza_Puanlari` | Üye ceza puan geçmişi (otomatik) |

---

## SORUN GİDERME

**"Veritabanı dosyası bulunamadı" hatası:**
→ `kutuphane_otomasyonu_v3.db` dosyasını EXE ile aynı klasöre kopyalayın.

**"dotnet bulunamadı" hatası:**
→ .NET 8 SDK'yı kurun: https://dotnet.microsoft.com/download

**Türkçe karakterler bozuk görünüyor:**
→ Komut İstemi'nde `chcp 65001` yazın, ardından DERLE.bat'ı çalıştırın.

**Uygulama açılmıyor (Windows Defender uyarısı):**
→ "Daha fazla bilgi" → "Yine de çalıştır" seçeneğini tıklayın.
   (Self-contained EXE'ler imzasız olduğu için bu uyarı normal karşılanabilir.)

---

## TEKNİK BİLGİLER

- **Dil:** C# (.NET 8)
- **Arayüz:** Windows Forms (WinForms)
- **Veritabanı:** SQLite (Microsoft.Data.Sqlite paketi)
- **Mimari:** Single-file self-contained publish (win-x64)
- **Paket:** Microsoft.Data.Sqlite 8.0.0

---

*Kütüphane Otomasyon Sistemi v1.0 — 2026*
