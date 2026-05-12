# EMLAK PORTALI — PROJE RAPORU

**Ders:** BMT-110 Bilgisayar Programlama  
**Proje Adı:** Emlak Portalı — Ankara İlan Yönetim Sistemi  
**Tarih:** Mayıs 2026

---

## ÖZET

Bu proje, BMT-110 Bilgisayar Programlama dersi kapsamında dönem sonu projesi olarak geliştirilmiştir. Ankara iline özel bir emlak ilan yönetim sistemi olan bu uygulama, kullanıcıların konut, arsa ve iş yeri ilanlarını görüntülemesine, aramasına, yeni ilan eklemesine ve favori yönetimi yapmasına olanak tanımaktadır. Uygulama masaüstü ortamında çalışmakta olup, kullanıcı dostu bir arayüz ile emlak arama sürecini kolaylaştırmayı amaçlamaktadır.

---

## İÇİNDEKİLER

1. Giriş
2. Projenin Amacı ve Kapsamı
3. Kullanılan Teknolojiler
4. Uygulamanın Genel Yapısı
5. Uygulama Özellikleri
6. Ekran Görüntüleri
7. Karşılaşılan Zorluklar ve Çözümler
8. Sonuç ve Öneriler
9. Kaynakça

---

## 1. GİRİŞ

Günümüzde emlak sektörü dijitalleşme ile birlikte hızlı bir dönüşüm yaşamaktadır. İnsanlar ev, iş yeri veya arsa ararken artık gazete ilanları yerine dijital platformları tercih etmektedir. Bu değişime ayak uydurmak amacıyla, Ankara iline özel bir emlak portalı uygulaması geliştirilmiştir.

Uygulama, kullanıcıların daire, müstakil ev, arsa ve iş yeri gibi farklı mülk tiplerinde ilan yayınlamasına, aramasına ve beğendiği ilanları favorilerine eklemesine imkân tanımaktadır. Sistemde iki farklı kullanıcı rolü bulunmaktadır: normal kullanıcı ve yönetici. Bu sayede hem bireysel kullanıcıların hem de sistem yöneticisinin ihtiyaçları karşılanmaktadır.

---

## 2. PROJENİN AMACI VE KAPSAMI

### 2.1 Amaç

- Ankara ilindeki emlak ilanlarının dijital ortamda etkin bir şekilde yönetilmesini sağlamak
- Kullanıcılara kolay ve hızlı ilan arama ve filtreleme imkânı sunmak
- Güvenli bir kullanıcı kayıt ve giriş sistemi oluşturmak
- Veritabanı yönetimi ve yazılım geliştirme becerilerini uygulamalı olarak pekiştirmek

### 2.2 Kapsam

Uygulama aşağıdaki temel özellikleri kapsamaktadır:

- Kullanıcı kayıt olma ve giriş yapma
- İlan ekleme, düzenleme, silme ve listeleme
- İlçe, mülk tipi, fiyat aralığı ve ilan türüne göre filtreleme
- İlanları favorilere ekleme ve yönetme
- Kullanıcı profil bilgilerini güncelleme
- Yönetici paneli ile kullanıcı ve ilan yönetimi

---

## 3. KULLANILAN TEKNOLOJİLER

| Kategori | Teknoloji |
|----------|-----------|
| Programlama Dili | C# |
| Uygulama Türü | Windows Forms (Masaüstü) |
| Veritabanı | Microsoft SQL Server |
| Geliştirme Ortamı | Visual Studio 2026 |
| Mimari | N-Tier (Katmanlı Mimari) |

---

## 4. UYGULAMANIN GENEL YAPISI

Uygulama, yazılım geliştirmede yaygın olarak kullanılan katmanlı mimari yapısında tasarlanmıştır. Bu yapı, uygulamanın farklı sorumluluklarını ayrı katmanlara bölerek kodun daha düzenli, anlaşılır ve sürdürülebilir olmasını sağlamaktadır.

**Katmanlar:**

- **Çekirdek Katman:** Uygulamanın temel yapı taşlarını içerir. Veri modelleri ve kurallar burada tanımlanmıştır.
- **Veri Erişim Katmanı:** Veritabanı ile doğrudan iletişim kuran katmandır. Verilerin okunması, yazılması ve güncellenmesi bu katmandan gerçekleştirilir.
- **İş Mantığı Katmanı:** Uygulamanın kurallarını ve iş akışlarını barındırır. Örneğin bir ilan eklenirken fiyatın sıfırdan büyük olması gerektiği gibi kontroller bu katmanda yapılır.
- **Arayüz Katmanı:** Kullanıcının doğrudan etkileşimde bulunduğu ekranlardır. Formlar, butonlar ve listeler bu katmanda yer alır.

### Veritabanı Yapısı

Veritabanında 5 ana tablo bulunmaktadır:

| Tablo | Açıklama |
|-------|----------|
| Kullanıcılar | Kayıtlı kullanıcı bilgileri (ad, soyad, e-posta, şifre, rol) |
| İlanlar | Emlak ilan bilgileri (başlık, fiyat, konum, özellikler) |
| İlçeler | Ankara ilçe bilgileri (Çankaya, Keçiören, Mamak vb.) |
| Mülk Tipleri | Mülk kategorileri (Daire, Müstakil Ev, Arsa, İş Yeri) |
| Favoriler | Kullanıcıların favori ilanları |

Tablolar arasında ilişkisel bağlantılar kurulmuştur. Örneğin her ilan bir kullanıcıya, bir ilçeye ve bir mülk tipine bağlıdır.

---

## 5. UYGULAMA ÖZELLİKLERİ

### 5.1 Kullanıcı Kayıt ve Giriş

Uygulamayı kullanmak için öncelikle kayıt olmak gerekmektedir. Kayıt sırasında ad, soyad, e-posta, telefon ve şifre bilgileri istenmektedir. Şifreler güvenlik amacıyla şifrelenmiş şekilde veritabanında saklanmaktadır. Kayıt olduktan sonra e-posta ve şifre ile giriş yapılabilir.

### 5.2 Ana Sayfa (Dashboard)

Giriş yapıldıktan sonra kullanıcıyı karşılayan ana sayfada şu bilgiler yer almaktadır:
- Sistemdeki aktif ilan sayısı
- Kullanıcının hesap türü bilgisi
- Son eklenen ilanların listesi
- Sol tarafta kolay erişim sağlayan menü paneli

### 5.3 İlan Arama ve Filtreleme

Kullanıcılar tüm ilanları listeleyebilir ve çeşitli kriterlere göre filtreleme yapabilir:
- **İlçeye göre:** Çankaya, Keçiören, Yenimahalle gibi Ankara ilçeleri
- **Mülk tipine göre:** Daire, müstakil ev, arsa veya iş yeri
- **İlan türüne göre:** Satılık veya kiralık
- **Fiyat aralığına göre:** Minimum ve maksimum fiyat belirleyerek

### 5.4 İlan Ekleme ve Yönetme

Kullanıcılar kendi ilanlarını ekleyebilir. İlan eklerken başlık, açıklama, fiyat, ilçe, mülk tipi, oda sayısı, metrekare, bina yaşı, kat numarası ve eşyalı olup olmadığı gibi bilgiler girilmektedir. Eklenen ilanlar daha sonra düzenlenebilir veya silinebilir.

### 5.5 İlan Detayı

Herhangi bir ilana tıklandığında ilanın tüm detayları görüntülenir: konum, fiyat, özellikler, ilan sahibi bilgileri ve açıklama. Bu ekrandan ilan favorilere eklenebilir veya çıkarılabilir.

### 5.6 Favori Yönetimi

Kullanıcılar beğendikleri ilanları favorilerine ekleyerek daha sonra kolayca erişebilir. Favoriler ekranında tüm favori ilanlar listelenir ve istenildiğinde favoriden çıkarılabilir.

### 5.7 Profil Yönetimi

Kullanıcılar profil sayfasından ad, soyad ve telefon bilgilerini güncelleyebilir, ayrıca isteğe bağlı olarak şifrelerini değiştirebilir.

### 5.8 Yönetici Paneli

Yönetici (Admin) olarak giriş yapan kullanıcılar, normal kullanıcılara ek olarak şu özelliklere erişebilir:
- Tüm kayıtlı kullanıcıları görüntüleme
- Sistem genelindeki istatistikleri takip etme

---

## 6. EKRAN GÖRÜNTÜLERİ

> **Not:** Bu bölüme uygulamanın çalışır halinden ekran görüntüleri eklenecektir.

1. Giriş Ekranı
2. Kayıt Ekranı
3. Ana Sayfa (Dashboard)
4. İlan Listesi ve Filtreleme
5. İlan Detay Ekranı
6. İlan Ekleme Ekranı
7. Favoriler Ekranı
8. Profil Ekranı

---

## 7. KARŞILAŞILAN ZORLUKLAR VE ÇÖZÜMLER

| Zorluk | Çözüm |
|--------|-------|
| Veritabanı tablolarının doğru ilişkilendirilmesi | Tablolar arasındaki bağlantılar dikkatli bir şekilde planlanarak foreign key ilişkileri kuruldu |
| Kullanıcı şifrelerinin güvenli saklanması | Şifreler doğrudan değil, şifrelenmiş (hashlenmiş) şekilde veritabanına kaydedildi |
| Aynı ilanın birden fazla kez favoriye eklenmesinin engellenmesi | Veritabanı seviyesinde benzersizlik kısıtlaması eklendi |
| Kullanıcı arayüzünün tutarlı ve modern görünmesi | Merkezi bir tema yönetim sistemi oluşturularak tüm ekranlara aynı tasarım uygulandı |
| Farklı kullanıcı rollerinin yönetimi | Normal kullanıcı ve yönetici rolleri tanımlanarak menü ve erişim yetkileri buna göre düzenlendi |

---

## 8. SONUÇ VE ÖNERİLER

### 8.1 Sonuç

Bu proje kapsamında, Ankara iline özel tam işlevsel bir emlak portalı uygulaması başarıyla geliştirilmiştir. Uygulama; kullanıcı kayıt/giriş, ilan yönetimi, filtreleme, favori sistemi ve yönetici paneli gibi temel modülleri eksiksiz olarak içermektedir.

Proje sürecinde veritabanı tasarımı, yazılım mimarisi, kullanıcı arayüzü geliştirme ve güvenlik konularında önemli deneyimler kazanılmıştır.

### 8.2 Gelecekte Yapılabilecek İyileştirmeler

- İlanlara fotoğraf ekleme özelliği
- Harita üzerinde ilan gösterimi
- İlan sahibi ile mesajlaşma sistemi
- Web ve mobil uygulama desteği
- Gelişmiş raporlama ve istatistik modülü

---

## 9. KAYNAKÇA

1. Microsoft, ".NET Documentation", https://learn.microsoft.com/en-us/dotnet/
2. Microsoft, "Entity Framework Core Documentation", https://learn.microsoft.com/en-us/ef/core/
3. Microsoft, "Windows Forms Documentation", https://learn.microsoft.com/en-us/dotnet/desktop/winforms/
4. Microsoft, "SQL Server Documentation", https://learn.microsoft.com/en-us/sql/sql-server/
5. Microsoft, "C# Programming Guide", https://learn.microsoft.com/en-us/dotnet/csharp/
