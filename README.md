# 🎓 Online Akademik Randevu Sistemi

![.NET Core](https://img.shields.io/badge/.NET_9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-07405E?style=for-the-badge&logo=sqlite&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap_5-563D7C?style=for-the-badge&logo=bootstrap&logoColor=white)
![MVC](https://img.shields.io/badge/Architecture-MVC-success?style=for-the-badge)

ASP.NET Core MVC ile geliştirilmiş, akademisyen ve öğrenciler arasındaki randevu süreçlerini dijitalleştiren çok kullanıcılı bir web uygulaması. Rol bazlı yetkilendirme, dinamik müsaitlik yönetimi, randevu oluşturma ve yönetim paneli özellikleri içerir.

## 🚀 Özellikler

Sistem 3 farklı kullanıcı rolü (Yetki) barındırır:
* **🛡️ Yönetici (Admin):** Sisteme akademisyen ve öğrenci ekler, genel doluluk istatistiklerini (Dashboard ve Grafikler) anlık takip eder.
* **👨‍🏫 Akademisyen:** Kendi haftalık programını yönetir ve öğrencilerin alabileceği müsait saat dilimlerini oluşturur.
* **🎓 Öğrenci:** Sistemdeki hocaları anlık olarak arayıp filtreler ve kendine uygun saatlere saniyeler içinde randevu alır.

## 🛠️ Kullanılan Teknolojiler

* **Backend:** C# / ASP.NET Core 9.0 (MVC)
* **Veritabanı:** SQLite & Entity Framework Core (Code-First)
* **Frontend:** HTML5, CSS3, Bootstrap 5, jQuery
* **Kullanıcı Deneyimi:** SweetAlert2 (Bildirimler), DataTables (Gelişmiş Tablolar), Chart.js (Grafikler)

## ⚙️ Kurulum (Yerel Ortamda Çalıştırma)

Projeyi kendi bilgisayarınızda çalıştırmak için aşağıdaki adımları izleyin:

1. Depoyu klonlayın:
   ```bash
   git clone [https://github.com/gokalpdasdelen02-ui/Okul-Projesi.git](https://github.com/gokalpdasdelen02-ui/Okul-Projesi.git)

2. Proje dizinine gidin:
   cd RandevuSistemi.Web

3. Veritabanını oluşturun (Migration):
   dotnet ef database update

4. Projeyi çalıştırın:
   dotnet run


   

