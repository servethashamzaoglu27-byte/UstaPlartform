# UstaPlatform (.NET 8)

## Amaç
Arcadia şehrindeki vatandaşların taleplerini ustalarla eşleştiren, fiyatlandırma kurallarını dinamik olarak uygulayabilen basit ama genişletilebilir bir platform.

---

## 📁 Proje Yapısı
UstaPlatform.sln
│
├─ UstaPlatform.Domain

├─ UstaPlatform.Pricing

├─ UstaPlatform.Infrastructure

├─ UstaPlatform.App

└─ plugins/

 - └─ LoyaltyDiscountRule.dll (isteğe bağlı eklenti)

---

## 🚀 Çalıştırma
1. Visual Studio’da çözümü aç.  
2. Başlangıç projesi olarak **UstaPlatform.App** seç.  
3. `plugins` klasörünü oluştur ve eklenti DLL’ini (örnek: LoyaltyDiscountRule.dll) buraya koy.  
4. Uygulamayı çalıştır.

---

## 🧮 Çalışma Akışı
1. Vatandaş bir talep oluşturur.  
2. Sistem en az yoğun ustayı seçer.  
3. İş emri oluşturulur.  
4. Fiyat motoru devreye girer:
   - Varsayılan kurallar (`WeekendRule`, `EmergencyRule`) uygulanır.
   - `plugins` klasöründeki yeni kurallar otomatik eklenir.
5. Son fiyat hesaplanır ve çıktıda gösterilir.

---

## 🔧 Kullanılan Özellikler
- **init-only** özellikler  
- **Indexer** (`Schedule[DateOnly]`)  
- **IEnumerable koleksiyon** (`Route`)  
- **OCP (Open/Closed Principle)** → Yeni fiyat kuralı DLL eklenebilir  
- **DIP (Dependency Inversion)** → PricingEngine sadece `IPricingRule` arayüzüne bağlıdır

---

## 🧩 Örnek Çıktı
=== UstaPlatform Demo ===

Vatandaş: Ayşe

Usta: Ahmet (Tesisat)

Talep: Acil su kaçağı

Tarih: 28.10.2025 14:35:12

Fiyat: 162 TL

Rota: (1,1) -> (2,2)

Eklenti yüklendi: LoyaltyDiscountRule


---

## ✍️ Not
Bu proje ödev rehberindeki gereksinimlerin tamamını karşılayacak şekilde sadeleştirilmiştir.  
İstersen `Schedule` ve `PricingEngine` için test senaryoları da eklenebilir.

