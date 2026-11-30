# YMH219-KeyEventLogger — Key Event Logger (Eğitsel)

Klavye olaylarının (KeyDown/KeyUp) nasıl yakalandığını gösteren eğitsel uygulama. **Yalnızca kendi penceresi aktifken** çalışır.

> Nesne Tabanlı Programlama (YMH 219) — Ek Uygulama Ödevi

## Kullanılan Teknolojiler / NuGet Paketleri
- C# / .NET 8
- Windows Forms (KeyPreview, KeyDown, KeyUp)
- System.IO (StreamWriter)
- Harici NuGet paketi yok

## Kurulum ve Çalıştırma
1. `KeyEventLogger.csproj` dosyasını Visual Studio 2022 ile açın.
2. F5 ile çalıştırın, **Başlat**'a basıp klavyeyi kullanın.

## Temel Özellikler
- Tuş adı ve zaman bilgisi ListBox'ta gösterilir
- Başlat / Durdur / Temizle butonları
- Kırmızı/gri gösterge ve metinle kayıt durumu
- Kayıtları .txt dosyasına kaydetme
- Toplam tuş sayısı ve en sık kullanılan 3 tuş istatistiği
- **Güvenlik sınırı:** global hook, gizli çalışma, otomatik başlatma, ağa gönderme YOKTUR

## Ekran Görüntüleri

<!-- Uygulamayı çalıştırılıp ekran görüntüleri docs/ klasörüne koyuldu-->
![Ekran görüntüsü 1](docs/ekran1.png)
![Ekran görüntüsü 2](docs/ekran2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Buton odaktayken yön tuşları form düzeyinde KeyDown olarak gelmeyebilir
- Tarih/saat filtreleme yok

## Öğrenci

**Ad Soyad:** MERVEGĞL SALTIK
**Öğrenci No:** 260541314

