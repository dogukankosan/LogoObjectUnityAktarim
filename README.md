# 📦 PostalCode - Smart Address & Zip Code Manager

![License](https://img.shields.io/github/license/dogukankosan/PostalCode?style=for-the-badge)
![Stars](https://img.shields.io/github/stars/dogukankosan/PostalCode?style=for-the-badge)
![Last Commit](https://img.shields.io/github/last-commit/dogukankosan/PostalCode?style=for-the-badge)
![.NET](https://img.shields.io/badge/.NET%20Framework-4.8%2B-blue?style=for-the-badge&logo=dotnet)

> **PostalCode**, ERP sistemleri (özellikle LOGO vb.) ve özel veritabanları için adres yönetimini dijitalleştiren, şehir/ilçe bazlı posta kodu seçimini otomatize eden profesyonel bir C#/.NET masaüstü çözümüdür.

---

## 🌟 Öne Çıkan Özellikler

* **🗂 Çoklu Veritabanı (Multi-Company) Desteği:** Tek bir arayüz üzerinden farklı şirket/şube veritabanlarına dinamik geçiş yapabilme.
* **🏙 Akıllı Posta Kodu Seçimi:** Excel tabanlı veri seti üzerinden Şehir > İlçe > Mahalle hiyerarşisi ile saniyeler içinde doğru posta koduna ulaşım.
* **📋 Toplu Adres Yönetimi:** Cari kartlar üzerindeki hatalı veya eksik posta kodlarını toplu olarak güncelleme ve valide etme.
* **🛠 Modern UI/UX:** DevExpress bileşenleri ile güçlendirilmiş, yüksek performanslı ve estetik grid yönetimi.
* **🌐 PTT Entegrasyonu:** Uygulama içerisinden ayrılmadan, yerleşik WebView üzerinden resmi PTT posta kodu sorgulama sayfasına erişim.
* **⚡ Hızlı Kayıt:** Seçilen verinin tek tıkla SQL Server tarafındaki ilgili tablolara anlık yansıtılması.

---

## 🏗 Proje Yapısı & Mimari

Uygulama, modüler bir yapı üzerine inşa edilmiştir:

| Dosya / Modül | Açıklama |
| :--- | :--- |
| `CompanyChoose.cs` | Dinamik SQL bağlantı yönetimi ve veritabanı seçim katmanı. |
| `Form1.cs` | Ana dashboard; cari kart listeleme, grid operasyonları ve toplu işlemler. |
| `PostaKodlari.cs` | Excel veri motoru; mahalle ve kod eşleştirme mantığının yönetimi. |
| `database.txt` | SQL Connection String konfigürasyon dosyası. |
| `excellocation.txt` | Posta kodu veri setinin (Excel) dosya yolu yapılandırması. |

---

## 🚀 Kurulum ve Yapılandırma

### 1. Ön Gereksinimler
* .NET Framework 4.8 veya üzeri
* MS SQL Server
* DevExpress UI Library (Grid ve Form bileşenleri için)

### 2. Adımlar
1.  **Projeyi Klonlayın:**
    ```bash
    git clone [https://github.com/dogukankosan/PostalCode.git](https://github.com/dogukankosan/PostalCode.git)
    ```
2.  **Veritabanı Ayarı:** `bin/Debug` (veya Release) klasöründeki `database.txt` dosyasına geçerli SQL bağlantı cümlenizi ekleyin.
3.  **Veri Seti Ayarı:** Posta kodlarını içeren Excel dosyasının yolunu `excellocation.txt` dosyasına tanımlayın.
4.  **Derleyin:** Visual Studio ile `PostalCode.sln` dosyasını açın ve `Build` işlemini gerçekleştirin.

---

## 💡 Kullanım Senaryosu

1.  **Giriş:** Uygulama açıldığında çalışılacak şirket veritabanını seçin.
2.  **Listeleme:** Ana ekranda posta kodu eksik olan veya güncellenmesi gereken cari kartlar listelenir.
3.  **Seçim:** Grid üzerinden bir satıra tıkladığınızda sağ panelde Excel'den beslenen şehir/ilçe listesi aktifleşir.
4.  **Güncelleme:** Doğru mahalle/semt seçimini yaptıktan sonra "Kaydet" butonu ile veritabanındaki `POSTA_KODU` alanını anlık güncelleyin.
5.  **PTT Kontrol:** Şüpheli durumlarda dahili WebView ile PTT üzerinden manuel teyit yapın.

---

## 🛠 Teknik Detaylar

* **Data Access:** `System.Data.SqlClient` ile yüksek performanslı SQL operasyonları.
* **Excel Engine:** Büyük veri setlerini (60.000+ satır) hızlı okuyabilen optimize edilmiş Excel entegrasyonu.
* **UI Components:** `DevExpress.XtraGrid` ve `XtraEditors` ile gelişmiş filtreleme ve sıralama özellikleri.

---

## 🤝 Katkıda Bulunma

1.  Projeyi Forklayın.
2.  Yeni bir Feature Branch oluşturun (`git checkout -b feature/YeniOzellik`).
3.  Değişikliklerinizi Commit edin (`git commit -m 'Yeni özellik eklendi'`).
4.  Branch'inizi Push edin (`git push origin feature/YeniOzellik`).
5.  Bir Pull Request açın.

---

## 📄 Lisans

Bu proje **MIT Lisansı** altında lisanslanmıştır. Daha fazla bilgi için `LICENSE` dosyasına göz atabilirsiniz.

---

## 📬 İletişim

* **👨‍💻 Geliştirici:** [@dogukankosan](https://github.com/dogukankosan)
* **🌐 LinkedIn:** [Doğukan Koşan](https://www.linkedin.com/in/dogukankosan/)
* **📢 Destek:** Bir hata bulursanız veya öneriniz varsa lütfen [Issues](https://github.com/dogukankosan/PostalCode/issues) kısmından bildirin.

---
<p align="center">
  Crafted with ❤️ for better address management.
</p>