# YemekSiparis

YemekSiparis, restoran ve yemek sipariş süreçlerini farklı kullanıcı rollerine göre yönetmek amacıyla geliştirilen C# tabanlı bir Windows masaüstü uygulamasıdır. Proje, YMH219 – Nesne Tabanlı Programlama dersi kapsamında hazırlanmıştır.

## Genel Bakış

Uygulama dört ana katmandan oluşur:

- **Domain:** Temel iş varlıkları ve alan kuralları.
- **Business:** Uygulama servisleri ve iş mantığı.
- **Data:** Veritabanı erişimi ve Entity Framework Core işlemleri.
- **UI:** Windows Forms ve DevExpress tabanlı kullanıcı arayüzü.

## Kullanıcı Rolleri

| Rol | İşlev |
|---|---|
| Customer | Restoranları ve ürünleri görüntüleme, sepete ekleme, sipariş takibi ve AI arama |
| RestaurantOwner | Gelen siparişleri ve restoran menüsünü yönetme |
| Courier | Teslimat işlemlerini görüntüleme ve durum güncelleme |
| Admin | Yönetim paneli, tüm siparişler ve kullanıcı yönetimi |

## Öne Çıkan Ekranlar

- `LoginForm` ve `RegisterForm`: Kimlik doğrulama ve kayıt.
- `MainForm`: DevExpress `FluentDesignForm` tabanlı ana pencere ve rol bazlı navigasyon.
- `RestaurantsPage`: Restoranların listelenmesi.
- `CustomerHomePage`: Kampanya slider'ı ve en çok satan ürünler.
- `CartPage` ve `OrdersPage`: Sepet ve müşteri siparişleri.
- `AiSearchPage`: Yapay zekâ destekli arama arayüzü.
- `OwnerOrdersPage` ve `MenuManagementPage`: Restoran sahibi işlemleri.
- `CourierPage`: Kurye teslimat ekranı.
- `AdminDashboardPage`, `AdminOrdersPage`, `UsersPage`: Yönetici işlemleri.

## UI Teması

`UiTheme` sınıfı ortak arayüz stillerini yönetir:

- Uygulamanın turuncu ağırlıklı renk paleti.
- Ortak yazı tipleri.
- Birincil ve ikon butonu stilleri.
- Kart ve GridView stilleri.
- Yuvarlatılmış dikdörtgen ve dairesel görsel çizim yardımcıları.
- DevExpress WXI global teması.

## CustomerHomePage

Müşteri ana sayfası açıldığında kampanyalar ve en çok satan ürünler servisler üzerinden yüklenir. Kampanya alanı 4,5 saniyede bir otomatik geçiş yapar; ileri/geri butonları ve gösterge noktalarıyla manuel kontrol de sunar. Kampanya kodu panoya kopyalanabilir. En çok satan ürünler kartlar halinde listelenir ve sepete eklenebilir.

## Kullanılan Teknolojiler

- C#
- .NET (hedef sürüm proje dosyasından kontrol edilmelidir)
- Windows Forms
- DevExpress WinForms 26.1.*
- Entity Framework Core
- LINQ ve async/await

## Kurulum ve Çalıştırma

1. Kaynak kodu bilgisayarınıza alın.
2. Çözümü Visual Studio ile açın.
3. Gerekli NuGet paketlerinin geri yüklenmesini bekleyin.
4. Veritabanı bağlantı ayarlarını kendi ortamınıza göre düzenleyin.
5. Projeyi derleyin.
6. `YemekSiparis` başlangıç projesini çalıştırın.

> Not: DevExpress bileşenlerinin çalışması için projede kullanılan DevExpress paketlerine/lisansına erişim gerekir. Hedef .NET sürümü ve veritabanı sağlayıcısı `.csproj` ve yapılandırma dosyalarından kontrol edilmelidir.

## Veritabanı

Uygulama başlangıcında Entity Framework Core migration ve başlangıç verisi hazırlama adımlarının çalıştırıldığı yapılandırılmıştır. Gerçek tablo adları, alanlar ve ilişkiler için `Domain` entity sınıfları, `DbContext` ve `Migrations` klasörü esas alınmalıdır.

## Derleme / Yayınlama

Visual Studio'da `Release` yapılandırmasını seçin. `Publish` adımında hedef işletim sistemi, dağıtım türü ve .NET Runtime gereksinimlerini belirleyin. Yayınlanan uygulamayı temiz bir Windows ortamında test edin. DevExpress bağımlılıkları ve veritabanı bağlantı ayarlarını dağıtım öncesinde kontrol edin.

## Proje Geliştirme Planı

Proje bir aylık geliştirme süresi esas alınarak dört haftaya ayrılmıştır:

1. **Hafta:** Gereksinim analizi, rol ve katman tasarımı, temel veri modeli.
2. **Hafta:** Giriş/kayıt, oturum yönetimi, rol bazlı navigasyon ve müşteri ekranları.
3. **Hafta:** Restoran sahibi, kurye, kampanya ve ürün kartları.
4. **Hafta:** Yönetici ekranları, arama, test, hata düzeltme ve dokümantasyon.

## Ekran Görüntüleri
![Giriş](screenshots/login.png)
![MüşteriAnaSayfa](screenshots/musterianasayfa.png)
![MüşteriRestoranlar](screenshots/musterirestoranlar.png)
![MüsteriSepetim](screenshots/musteri_sepetim.png)

## Bilinen Geliştirme / Teslim Notları

- PDF raporlama özelliği mevcut paylaşılan kod parçalarından doğrulanamamıştır; teslim öncesinde kontrol edilmelidir.
- ER diyagramı gerçek EF Core entity ve migration dosyalarıyla karşılaştırılmalıdır.
- Class ve Interaction UML diyagramları son kaynak kod üzerinden güncellenmelidir.
- Testler tüm roller ve hata senaryoları için tamamlanmalıdır.

## Kaynaklar

- [Claude](https://claude.ai/)
- [Gemini](https://gemini.google.com/)
- [ChatGPT](https://chatgpt.com/)
- [Stack Overflow](https://stackoverflow.com/)
- [YouTube Eğitim Serisi 1](https://www.youtube.com/watch?v=uaE6wprozII&list=PL4HegTSNb5KGj9SXs_8zXSWHoRm3Z94JF)
- [YouTube Eğitim Serisi 2](https://www.youtube.com/watch?v=uaE6wprozII&list=PLlCANf2d8P7Im2-NZHuG6k-CNZjqNmf_1)
- [DevExpress WinForms Documentation](https://docs.devexpress.com/WindowsForms/)
- [Microsoft Learn – .NET](https://learn.microsoft.com/dotnet/)

## Öğrenci Bilgileri

- Öğrenci: Yusuf Tilli
- Öğrenci No: 260541301
- Ders: YMH219 – Nesne Tabanlı Programlama
