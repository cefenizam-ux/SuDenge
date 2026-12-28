# SuDenge

C# Windows Forms ile günlük su tüketimi takip uygulaması. SKA 6 ile ilişkilidir.

## Çalıştırma

Windows ve .NET 10 SDK gerekir. SuDenge.slnx dosyasını Visual Studio’da açın. SuDenge.Desktop projesini başlangıç projesi seçip Ctrl+F5 kullanın.

    dotnet build SuDenge.slnx
    dotnet run --project SuDenge.Desktop
    dotnet run --project SuDenge.Tests

## Kullanım

Yönetici rolünde birim, tarih ve litre seçerek kayıt ekleyin. Günlük hedefi değiştirip durumların güncellendiğini görün. Sakin rolünde yalnızca A-01 birimi gösterilir. Rol seçimi ders amaçlı simülasyondur. Kayıtlar yerel uygulama verileri altında JSON dosyasında saklanır.

## Nesne yönelimli yapı

Kullanici soyut sınıfı Yonetici ve Sakin sınıflarının temelidir. ITuketimRaporu arayüzünü TuketimServisi uygular. GunlukTuketimServisi sanal durum metodunu override eder. Model, arayüz ve kontroller ayrı projelerdedir.

## Video çekimi

1. Visual Studio’da çözüm gezginini ve TuketimServisi.cs dosyasını gösterin.
2. Kullanici soyut sınıfını, ITuketimRaporu arayüzünü ve override metodunu açıklayın.
3. Ctrl+F5 ile SuDenge.Desktop projesini çalıştırın.
4. A-01 için 300 L ve A-02 için 800 L kayıt ekleyin.
5. Hedefi 700 L yapın, durumun değişimini gösterin. Sakin rolüne geçip filtreyi gösterin.
6. Kaydı durdurup Drive’a yükleyin ve öğretmenin erişebileceği bağlantıyı alın.

## PDF

Teslim/SuDenge-final-taslak.pdf bağlantılar eklenince tamamlanır. ReportLab ve Pillow bulunan Python ortamında aşağıdaki komut PDF’yi yeniden üretir.

    python teslim_olustur.py --github "https://github.com/kullanici/depo" --video "https://drive.google.com/..."
