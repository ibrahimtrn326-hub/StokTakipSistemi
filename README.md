 Stok Takip Sistemi

ASP.NET Core MVC ve Entity Framework Core kullanılarak geliştirilmiş bir stok takip web uygulamasıdır.

Uygulama üzerinden ürün ve kategori yönetimi yapılabilir, stok bilgileri takip edilebilir ve ürünler çeşitli kriterlere göre aranıp filtrelenebilir.

## 🚀 Özellikler

- 📦 Ürün ekleme
- ✏️ Ürün güncelleme
- 🗑️ Ürün silme
- 🔍 Ürün detaylarını görüntüleme
- 📂 Kategori ekleme ve silme
- 🔗 Ürün - Kategori ilişkisi
- 🔎 Ürün adına göre arama
- 📂 Kategoriye göre filtreleme
- 🔎📂 Arama ve kategori filtresini birlikte kullanma
- 📊 Dashboard ve stok grafikleri
- ⚠️ Stok kontrolü
- ✨ Animasyonlu modern arayüz
- 🛡️ Form doğrulama ve hata kontrolleri

## 🛠️ Kullanılan Teknolojiler

- C#
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- HTML5
- CSS3
- Bootstrap
- JavaScript
- Chart.js
- Git & GitHub

## 🗄️ Veritabanı Yapısı

Projede temel olarak aşağıdaki tablolar kullanılmaktadır:

### Ürünler

- UrunID
- UrunAdi
- Fiyat
- Stok
- KategoriID

### Kategoriler

- KategoriID
- KategoriAdi

Ürünler ve kategoriler arasında ilişki bulunmaktadır.

## 📊 Dashboard

Dashboard üzerinden stok durumu ve ürünlerle ilgili temel bilgiler görsel olarak takip edilebilir.

## 🔎 Arama ve Filtreleme

Ürünler;

- Ürün adına göre aranabilir.
- Kategoriye göre filtrelenebilir.
- Arama ve kategori filtresi aynı anda kullanılabilir.

## 💻 Kurulum

Projeyi bilgisayarınızda çalıştırmak için:

1. Repoyu klonlayın.

```bash
(https://github.com/ibrahimtrn326-hub/StokTakipSistemi)
Projeyi Visual Studio ile açın.
appsettings.json içerisindeki SQL Server bağlantı cümlenizi kendi bilgisayarınıza göre düzenleyin.
Veritabanını oluşturun:
Update-Database
Projeyi çalıştırın:
dotnet run

StokTakipSistemi
│
├── Controllers
│   ├── HomeController.cs
│   ├── UrunController.cs
│   └── KategoriController.cs
│
├── Models
│   ├── Urun.cs
│   └── Kategori.cs
│
├── Data
│   └── AppDbContext.cs
│
├── Views
│   ├── Home
│   ├── Urun
│   └── Kategori
│
├── wwwroot
│   ├── css
│   └── js
│
└── Program.cs
<img width="1916" height="896" alt="Ekran görüntüsü 2026-08-16 165340" src="https://github.com/user-attachments/assets/67342b58-791b-4318-bf4c-f0ff3dbb3572" />

<img width="1900" height="907" alt="Ekran görüntüsü 2026-08-16 165420" src="https://github.com/user-attachments/assets/d6048dc0-b6b4-4c6f-bf9f-fd8ab1074e5d" />

<img width="1900" height="899" alt="Ekran görüntüsü 2026-08-16 165452" src="https://github.com/user-attachments/assets/dac3ac68-96e8-4bcb-ae6d-c9ec020376dd" />




