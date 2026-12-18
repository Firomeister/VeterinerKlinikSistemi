# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

* **Öğrenci Numarası:** b241210102
* **Adı Soyadı:** Fırat Usta
* **Ders Grubu:** 1-A
* **GitHub Deposu:** https://github.com/Firomeister/VeterinerKlinikSistemi

---

## 1. Proje Tanıtımı
Bu proje, ASP.NET Core MVC (.NET 10) kullanılarak geliştirilmiş bir **Veteriner Kliniği Randevu ve Hasta Takip Sistemi**dir. Sistem; veteriner kliniklerinin ve sundukları hizmetlerin (süre/ücret) tanımlanmasını, veteriner hekimlerin uzmanlık alanları ile haftalık müsaitlik saatlerinin yönetilmesini, hayvan sahiplerinin evcil hayvanlarını ve aşı geçmişlerini takip etmesini, hizmet süresi dikkate alınarak çakışma kontrollü randevu oluşturma ve onay/red süreçlerini, LINQ tabanlı REST API servislerini ve yapay zekâ asistanlarının çağırabileceği MCP (Model Context Protocol) sunucusunu içermektedir.

## 2. Kullanılan Teknolojiler
* **Backend:** ASP.NET Core MVC (.NET 10), C#, Entity Framework Core (Code First & Migrations), LINQ
* **Veritabanı:** SQLite (`VeterinerKlinik.db` — bağlantı dizesi `User Secrets` ile gizlenmiştir)
* **Kimlik Doğrulama & Yetkilendirme:** ASP.NET Core Identity (`Admin`, `Veteriner`, `Uye` rolleri)
* **Yapay Zekâ Entegrasyonu:** `ModelContextProtocol.AspNetCore` (MCP C# SDK)
* **Frontend:** Bootstrap 5, HTML5, CSS3, JavaScript, jQuery Validation

## 3. Veritabanı Modeli (ER Diyagramı)
```mermaid
erDiagram
    UygulamaKullanicisi ||--o{ EvcilHayvan : "sahip olur"
    Klinik ||--o{ Hizmet : "sunar"
    Klinik ||--o{ Veteriner : "calistirir"
    Veteriner ||--o{ VeterinerHizmet : "verir"
    Hizmet ||--o{ VeterinerHizmet : "atanir"
    Veteriner ||--o{ VeterinerMusaitlik : "musaitlik"
    EvcilHayvan ||--o{ AsiKaydi : "asi gecmisi"
    EvcilHayvan ||--o{ Randevu : "randevu alir"
    Veteriner ||--o{ Randevu : "bakar"
    Hizmet ||--o{ Randevu : "icerir"
```

## 4. REST API Uçları ve Örnek İstek/Cevap
REST API katmanı `Controllers/Api/` altında yer alır, LINQ sorguları ile filtreleme yapar, entity yerine anonim DTO nesneleri ve uygun HTTP durum kodlarını (`200 OK`, `404 NotFound`) döndürür:

* `GET /api/VeterinerApi` — Tüm veterinerleri, bağlı oldukları kliniği, hizmetleri ve müsaitlik saatlerini listeler.
* `GET /api/VeterinerApi?uzmanlik=Cerrahi&tarih=2026-12-23` — LINQ ile uzmanlık alanına ve belirtilen tarihteki müsaitlik durumuna göre filtreler.
* `GET /api/VeterinerApi/{id}` — Tekil veteriner detayını döndürür (`200 OK` / `404 NotFound`).
* `GET /api/RandevuApi/Ozet` — Sistem genel istatistiklerini JSON olarak döndürür.
* `GET /api/RandevuApi?durum=Bekliyor&veterinerId=1` — Admin/Veteriner yetkisiyle randevuları filtreler.

**Örnek Cevap (`GET /api/RandevuApi/Ozet`):**
```json
{
  "toplamKlinik": 1,
  "toplamVeteriner": 1,
  "toplamHizmet": 1,
  "toplamEvcilHayvan": 1,
  "toplamRandevu": 1,
  "bekleyenRandevu": 1
}
```

### REST API Ekran Görüntüleri
![Sistem Özeti API](docs/api-ozet.png)
![Tüm Veterinerler API](docs/api-veterinerler.png)

## 5. MCP (Model Context Protocol) Araçları
Uygulama, `ModelContextProtocol.AspNetCore` paketi ile `/mcp` ucu üzerinden yetkilendirme korumalı (`RequireAuthorization`) bir MCP sunucusu sağlar. Tüm iş kuralları MVC ve API ile ortak olarak `Models/Servisler/VeterinerServisi.cs` katmanında yürütülür:

1. `uygun_saatler(hizmetId, tarih)` — Belirtilen hizmet ve tarih için uygun veteriner hekimleri ve müsaitlik saatlerini listeler.
2. `asi_takvimi(hayvanAdi)` — Evcil hayvanın geçmiş ve yaklaşan aşı kayıtlarını döndürür.
3. `randevu_olustur(evcilHayvanId, veterinerId, hizmetId, randevuTarihi)` — Müsaitlik ve saat çakışması kontrolü yaparak `Bekliyor` durumunda yeni randevu oluşturur; çakışma varsa nedenini açıklar (veri yazan araç).

### MCP Inspector Test Ekran Görüntüsü
![MCP Inspector Testi](docs/mcp-inspector.png)

## 6. Kurulum ve Çalıştırma
1. **Depoyu Klonlayın:**
   ```bash
   git clone [https://github.com/Firomeister/VeterinerKlinikSistemi.git](https://github.com/Firomeister/VeterinerKlinikSistemi.git)
   cd VeterinerKlinikSistemi/VeterinerKlinikSistemi
   ```
2. **Gizli Bağlantı Dizesini Tanımlayın (`User Secrets`):**
   Güvenlik gereği bağlantı dizesi `appsettings.json` içinde boş bırakılmıştır. Yerel ortamda aşağıdaki komutla tanımlanır:
   ```powershell
   dotnet user-secrets set "ConnectionStrings:VarsayilanBaglanti" "Data Source=VeterinerKlinik.db"
   ```
3. **Veritabanını Oluşturun (Migration):**
   ```powershell
   dotnet ef database update
   ```
   *(Visual Studio Paket Yöneticisi Konsolu'nda: `Update-Database`)*
4. **Uygulamayı Çalıştırın:**
   ```powershell
   dotnet run
   ```
5. **Varsayılan Admin Hesabı ile Giriş:**
   Uygulama ilk kez başlatıldığında `VeritabaniBaslatici` otomatik olarak `Admin`, `Veteriner` ve `Uye` rollerini ve varsayılan yönetici hesabını oluşturur:
   * **E-posta:** `b241210102@sakarya.edu.tr`
   * **Şifre:** `sau`