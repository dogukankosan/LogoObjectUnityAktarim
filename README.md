# 🚀 LogoObjectUnity - Advanced ERP Integration Suite

![License](https://img.shields.io/github/license/dogukankosan/LogoObjectUnity?style=for-the-badge)
![Stars](https://img.shields.io/github/stars/dogukankosan/LogoObjectUnity?style=for-the-badge)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-blue?style=for-the-badge&logo=dotnet)
![LOGO](https://img.shields.io/badge/LOGO-Unity%20Objects-orange?style=for-the-badge)

> **LogoObjectUnity**, Excel üzerindeki verileri LOGO Tiger/Go3 sistemlerine yüksek performans ve maksimum güvenlik ile aktaran, modern Dark UI tasarımına sahip profesyonel bir entegrasyon çözümüdür.

<img width="1256" height="845" alt="indir" src="https://github.com/user-attachments/assets/2e554eb5-6f26-467a-8f62-14d7161170f5" />


---

## 🌟 Öne Çıkan Özellikler

* **🌑 Modern Dark Mode UI:** DevExpress bileşenleri ve özel `GDI+` çizim metodları ile optimize edilmiş, göz yormayan profesyonel arayüz.
* **⚡ LOGO Unity Objects Entegrasyonu:** `L10005` lisans anahtarı ve COM interop üzerinden LOGO ERP sistemine doğrudan ve hatasız veri transferi.
* **🔐 Üst Düzey Güvenlik:** * **AES-256 CBC:** Hassas bağlantı verilerini SQLite üzerinde şifreli saklama.
  * **Hardware ID:** Makine bazlı lisans doğrulama sistemi.
* **📊 Akıllı Excel Motoru:** `EPPlus` kütüphanesi ile hızlı veri okuma, dinamik şablon oluşturma ve ön-validasyon işlemleri.
* **🛠 Otomatik Veri Onarımı:** Aktarım sırasında eksik olan **Lot/Seri** bilgilerini SQL üzerinden otomatik olarak tespit eder ve `SERILOTN` tablolarına anlık ekleyerek aktarımı kesintisiz sürdürür.
* **🎯 UI Feedback:** İşlem durumlarını gösteren dinamik durum dotları (`C_SUCCESS`, `C_DANGER`, `C_WARN`) ve akıcı Progress Bar yönetimi.

---

## 🏗 Teknik Mimari

Proje, kurumsal ihtiyaçlara cevap verecek modüler bir yapıdadır:

| Modül | Teknik Sorumluluk |
| :--- | :--- |
| `ProductionLogoForm.cs` | **Ana Motor:** Aktarım mantığı, Excel işleme ve dinamik UI yönetimi. |
| `DatabaseManager.cs` | **Veri Güvenliği:** SQLite bağlantısı ve AES-256 şifreleme/deşifreleme işlemleri. |
| `LicenseChecker.cs` | **Lisanslama:** Donanım kimliği bazlı API üzerinden uzaktan lisans kontrolü. |
| `HardwareInfo.cs` | **Hardware ID:** CPU ve HDD üzerinden makineye özel eşsiz anahtar üretimi. |

---

## 🚀 Kurulum ve Başlatma

1.  **Bağlantı Ayarları:** `LogoObjectUnityWF/Database/Settings.db` boş bir şablon veritabanıdır ve derlemede çıktı klasörüne kopyalanır. Demo giriş: kullanıcı adı `admin`, şifre `admin` (canlı kullanımda değiştirin).
2.  **SQL Yapılandırması:** SQL Server bağlantı cümlesini `database.txt` veya uygulama içi ayarlar panelinden tanımlayın.
3.  **LOGO Servisleri:** LOGO Unity Objects (LObjects.exe) servisinin sunucuda kayıtlı ve çalışır durumda olduğunu doğrulayın.
4.  **Lisans API:** `LogoObjectUnityLicenceAPI/Database/LicenseDB_Setup.sql` dosyasını SSMS ile çalıştırarak lisans veritabanını (`Licenses`, `ApiLogs`) oluşturun; ardından `appsettings.example.json` dosyasını `appsettings.json` olarak kopyalayıp bağlantı bilgilerini girin.
5.  **Derleme:** Visual Studio 2022+ ile `.sln` dosyasını açın ve `Build` edin.

---

## 💡 Aktarım Akışı (WorkFlow)

1.  **Validasyon:** Excel'deki malzeme kodları LOGO SQL tabloları üzerinden kontrol edilir.
2.  **Ön İşlem:** Eğer veri setinde yeni Lot/Seri numaraları varsa, bunlar SQL üzerinden LOGO standartlarına uygun şekilde otomatik açılır.
3.  **Aktarım:** Unity Objects üzerinden `DO_SALES_DISPATCHES` veya ilgili fiş türü ile LOGO'ya veri basılır.
4.  **Raporlama:** Başarılı ve hatalı kayıtlar grid üzerinde renk kodlarıyla kullanıcıya raporlanır.

---

## 🛠 Kullanılan Teknolojiler

* **UI:** DevExpress WinForms & Custom GDI+ Rendering
* **Database:** MS SQL Server & SQLite
* **Excel:** EPPlus
* **Security:** System.Security.Cryptography (AES-256)
* **Integrator:** Logo Unity Objects (COM Interop)

---

## 📄 Lisans

Bu proje **MIT Lisansı** altında korunmaktadır.

---

## 📬 İletişim

* **👨‍💻 Geliştirici:** [@dogukankosan](https://github.com/dogukankosan)
* **📢 Destek:** Karşılaştığınız sorunlar için [Issues](https://github.com/dogukankosan/LogoObjectUnity/issues) sekmesini kullanabilirsiniz.

---
<p align="center">
  <i>"Verimlilik için tasarlandı, güvenlik için kodlandı."</i>
</p>
