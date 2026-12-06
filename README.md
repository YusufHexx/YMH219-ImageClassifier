
# YMH219 - Image Classifier

ML.NET kullanılarak geliştirilen görüntü sınıflandırma uygulaması.

## Proje Hakkında

Bu uygulama, kullanıcının seçtiği görüntüleri makine öğrenmesi kullanarak sınıflandırır.

Model iki kategori üzerinde eğitilmiştir:
- Kedi
- Köpek

## Kullanılan Teknolojiler

- C#
- .NET 8
- Windows Forms
- ML.NET
- Microsoft.ML.Vision
- TensorFlow

## Özellikler

- Görüntü seçme
- Seçilen görüntüyü PictureBox üzerinde gösterme
- Kedi ve köpek sınıflandırması
- ML.NET ile model eğitimi
- Tahmin sonucunu gösterme
- Güven skorunu gösterme
- Model kaydetme ve yükleme
- Hata yönetimi

## Veri Seti

Eğitim ve test görüntüleri ayrı klasörlerde tutulmaktadır.

DataSet/
- Training/
  - Kedi/
  - Kopek/
- Test/
  - Kedi/
  - Kopek/

## Çalıştırma
1. Projeyi github üzerinden klonlayın.
2. Projeyi Visual Studio ile açın.
3. NuGet paketlerini yükleyin.
4. DataSet klasörünü hazırlayın.
5. Uygulamayı başlatın.
6. Modeli Eğit butonuna basın.
7. Görüntü seçerek tahmin yapın.

## Ekran Görüntüleri

### Ana Ekran
![Ana Ekran](screenshots/ana-ekran.png)

### Modelin Eğitimi
![Model Eğitimi](screenshots/model-egit.png)


### Tahmin Sonucu
![Tahmin Sonucu](screenshots/tahmin-sonucu.png)
![Tahmin Sonucu2](screenshots/tahmin-sonucu2.png)

## Bilinen Sınırlamalar

- Model yalnızca eğitimde kullanılan kategorileri sınıflandırır.
- Tahmin başarısı veri setinin kalitesine bağlıdır.
- Eğitim süresi bilgisayarın donanımına göre değişir.
- Model iki kategoriyle sınırlandırılmıştır.

## Geliştirme Notları

Gelecekte yeni kategoriler eklenebilir ve toplu görüntü sınıflandırma özelliği geliştirilebilir.

## Geliştirici

Ad Soyad: Yusuf Tilli
Öğrenci No: 260541301
