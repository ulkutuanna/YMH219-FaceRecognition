# YMH219-FaceRecognition

Nesne Tabanlı Programlama dersi, Ek Uygulama Ödevleri: **7. Ödev: OpenCV ile Yüz Algılama ve Tanıma**

## Projenin Amacı

Bu proje, OpenCV tabanlı bir C# kütüphanesi kullanarak kameradan veya dosyadan alınan görüntüde
**yüz bölgelerini tespit eden** ve küçük, yerel bir örnek küme üzerinde **temel yüz tanıma / etiketleme**
yapan bir Windows Forms uygulamasıdır.

Uygulama şunları yapar:
- Kamera görüntüsünü veya seçilen resmi arayüzde gösterir.
- Algılanan her yüzü yeşil bir dikdörtgenle işaretler. Aynı karedeki birden fazla yüzü de işaretler.
- Kullanıcının kaydettiği örneklerle modeli eğitir (en az 2 etiket gerekir).
- Tahmin edilen etiketi ve güven skorunu hem görüntünün üzerinde hem de arayüzde gösterir.
- Kamera veya model dosyası bulunamadığında kullanıcıya hata mesajı gösterir.

## Kullanılan Teknolojiler

| Teknoloji | Kullanım amacı |
|---|---|
| C# / .NET Framework, Windows Forms | Uygulama ve arayüz |
| **OpenCvSharp4** (NuGet) | OpenCV'nin C# sarmalayıcısı |
| **OpenCvSharp4.runtime.win** (NuGet) | OpenCV'nin Windows yerel (native) dosyaları |
| **OpenCvSharp4.Extensions** (NuGet) | OpenCV görüntüsünü (`Mat`) PictureBox için `Bitmap`'e çevirme |
| Haar Cascade (`haarcascade_frontalface_default.xml`) | Yüz algılama |
| LBPH Face Recognizer | Yüz tanıma |

## Proje Yapısı

```
YMH219-FaceRecognition/
├─ Modeller/
│   └─ haarcascade_frontalface_default.xml   # Yüz algılama modeli
├─ screenshots/                              # README ekran görüntüleri
├─ YuzTanimaServisi.cs                       # Algılama, hazırlama, eğitim ve tanıma işlemleri
├─ Form1.cs                                  # Arayüz: kamera, butonlar, PictureBox güncelleme
├─ Program.cs
└─ README.md
```

### Sınıf Tasarımı

- **`YuzTanimaServisi`**: OpenCV ile ilgili tüm işleri yürütür.
  - `YuzleriBul()`: Görüntüdeki yüzlerin konumlarını (`Rect[]`) döndürür.
  - `YuzuHazirla()`: Yüzü keser; gri tonlu, 100x100 boyutlu ve ışığı dengelenmiş hale getirir.
  - `Egit()`: `Ornekler/<etiket>/` klasörlerindeki örneklerle LBPH modelini eğitir.
  - `Tani()`: Yüzün etiketini ve mesafe değerini döndürür.
- **`Form1`**: Yalnızca arayüzden sorumludur (butonlar, zamanlayıcı, PictureBox, hata mesajları).

## Çalıştırma Adımları

1. Depoyu klonlayın:
   ```
   git clone https://github.com/<kullanici-adi>/YMH219-FaceRecognition.git
   ```
2. `YMH219-FaceRecognition.sln` dosyasını **Visual Studio 2022** ile açın.
3. NuGet paketleri otomatik olarak geri yüklenir. Yüklenmezse çözüme sağ tıklayıp **NuGet Paketlerini Geri Yükle** seçeneğini kullanın.
4. Platform hedefinin **x64** olduğundan emin olun (**Proje Özellikleri → Derleme → Platform hedefi: x64**).
5. **F5** ile çalıştırın.

### Kullanım

1. **Kamera Başlat** ile kamerayı açın ya da **Görüntü Seç** ile bir resim yükleyin.
2. **Etiket** kutusuna bir ad yazın (yalnızca İngilizce harf, rakam ve `_` kullanılabilir).
3. **Yüz Kaydet** ile o etiket için birkaç örnek kaydedin. Aynı işlemi ikinci bir etiket için tekrarlayın.
4. **Modeli Eğit** düğmesine basın.
5. Sonraki görüntülerde tahmin edilen etiket ve güven skoru gösterilir.

> Güven skoru, LBPH algoritmasının verdiği mesafe değerinden yaklaşık olarak hesaplanır
> (`güven = 100 - mesafe`). Mesafe eşik değerin (80) üzerindeyse sonuç **"Bilinmiyor"** olarak gösterilir.

## Ekran Görüntüleri

### Yüz Algılama (aynı karede birden fazla yüz)
![Yüz algılama](screenshots/algilama.png)

### Yüz Tanıma (etiket ve güven skoru)
![Yüz tanıma](screenshots/tanima.png)

## Kapsam ve Güvenlik

- Bu çalışma yalnızca ders kapsamında yapılmıştır.
- Ekran görüntülerinde ve testlerde **gerçek bir kişiye ait olmayan, bilgisayarla çizilmiş örnek yüzler** kullanılmıştır.
- Kaydedilen yüz örnekleri (`Ornekler` klasörü) yalnızca yerel bilgisayarda tutulur ve depoya yüklenmez.
- Uygulama, kamusal alanlarda izinsiz kimlik takibi, gizli görüntü toplama veya kişileri uzaktan izleme amacıyla kullanılamaz.

## İsteğe Bağlı Geliştirmeler

- [x] Algılanan yüzleri etiket adına göre ayrı klasörlere kaydetme
- [x] Aynı karede birden fazla yüzü işaretleme
- [x] Basit eğitim / veri ekleme ekranı (Etiket + Yüz Kaydet + Modeli Eğit)

## Öğrenci Bilgileri
- Ad Soyad: Ülkü Tuanna Kara
- Öğrenci No: 250541077