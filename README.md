# Matematik Yarışı

Süre dolmadan matematik sorularını cevaplayıp puan toplanan ve seviye atlanan bir Windows masaüstü oyunu.
C# Windows Forms, .NET 8 ve SQLite ile yazıldı.

## Gerekenler

- Windows 10 veya 11
- .NET SDK 8 veya daha yenisi (`dotnet --list-sdks` komutuyla kontrol edilebilir)
- İlk derlemede internet bağlantısı (NuGet paketleri indirilir)
- İsteğe bağlı: Visual Studio 2022 (17.8 veya üstü), ".NET desktop development" iş yüküyle

SQLite için ayrıca bir program kurmak gerekmez.

Not: Proje Visual Studio 2022 ile açılabilsin diye .NET 8'i hedefliyor. .NET 8'in resmi desteği 10 Kasım 2026'da bitti. Program, bilgisayarda .NET 8 yoksa daha yeni bir .NET çalışma zamanıyla da açılır (`RollForward` ayarı).

## Kurulum

1. `dotnet --list-sdks` komutunu çalıştır. Listede 8 ya da daha büyük bir sürüm varsa 3. adıma geç.
2. SDK yoksa <https://dotnet.microsoft.com/download> adresinden .NET SDK'yı indirip kur.
3. Proje klasörünü bilgisayara kopyala. Zip olarak geldiyse önce klasöre çıkar.
4. "Çalıştırma" bölümündeki adımlarla programı başlat. NuGet paketleri ilk derlemede kendiliğinden iner.

## Klasör yapısı

```
MatematikYarisi.sln
README.md
Proje_Raporu.docx
MatematikYarisi\
  MatematikYarisi.csproj     Proje ayarları ve NuGet paketleri
  Program.cs                 Başlangıç noktası, veritabanını hazırlar
  Veriler\
    sorular.txt              Soru havuzu
  Siniflar\
    Kullanici.cs             Giriş yapan kullanıcının bilgileri
    Seviye.cs                Seviyenin süresi, soru puanı ve geçme puanı
    Soru.cs                  Bir soru ve doğru cevabı
    OyunSonucu.cs            Biten oyunun sonucu
    SeviyeRaporu.cs          Rapor formundaki seviye özeti
    ParolaIslemleri.cs       Parola hash işlemleri
    Veritabani.cs            Bütün SQLite sorguları
    SoruDosyasi.cs           sorular.txt dosyasını okur
    OzetDosyasi.cs           Oyun özetini dosyaya yazar
    Mesaj.cs                 Bilgi, uyarı ve hata mesajları
  Formlar\                   Her form .cs ve .Designer.cs dosyasından oluşur
    GirisFormu               Kayıt ve giriş
    AnaMenuFormu             Menü ve seviye seçimi
    OyunFormu                Oyun ve sonuç ekranı
    SkorTablosuFormu         Skor listesi
    GrafikRaporFormu         Grafik ve seviye raporu
```

## Çalıştırma

**Visual Studio ile:** `MatematikYarisi.sln` dosyasını aç, paketlerin indirilmesini bekle ve F5'e bas.

**Komut satırı ile:** `MatematikYarisi.sln` dosyasının bulunduğu klasörde şu komutu çalıştır:

```powershell
dotnet run --project MatematikYarisi
```

Veritabanı ve tablolar program ilk açıldığında kendiliğinden oluşur.

## Örnek kullanıcı oluşturma

Program hazır kullanıcıyla gelmez. İlk kullanıcı şöyle eklenir:

1. Giriş ekranında **Kayıt Ol** sekmesine geç.
2. Kullanıcı adı: `ornek_ogrenci`, parola ve parola tekrarı: `deneme123`.
3. **Kayıt Ol** düğmesine bas. Program giriş sekmesine döner ve kullanıcı adını doldurur.
4. Parolayı yazıp **Giriş Yap** düğmesine bas.

## Oyun kuralları

| | Seviye 1 | Seviye 2 |
|---|---|---|
| İşlemler | Toplama, çıkarma | Çarpma, bölme |
| Toplam süre | 60 saniye | 45 saniye |
| Doğru cevap | 10 puan | 20 puan |
| Geçme puanı | 60 | 120 |

- Her oyunda soru havuzundan rastgele 10 soru gelir.
- Oyun, sorular bitince ya da süre dolunca sona erer.
- Yanlış cevap puan düşürmez. Boş bırakılan ya da sayı olmayan cevap yanlış sayılmaz, program yeniden cevap ister.
- Seviye 2, Seviye 1'den bir oyunda en az 60 puan alınınca açılır.

## Programın kullandığı dosyalar

Üç dosya da çalışan `MatematikYarisi.exe` dosyasının yanındadır. Visual Studio ya da `dotnet run` ile çalıştırınca bu klasör `MatematikYarisi\bin\Debug\net8.0-windows\` olur.

| Dosya | Ne işe yarar |
|---|---|
| `Veriler\sorular.txt` | Soru havuzu. Derlemede proje klasöründen kopyalanır. |
| `matematik_yarisi.db` | SQLite veritabanı. |
| `OyunOzetleri\kullaniciAdi_yyyyMMdd_HHmmss.txt` | Oyun özeti. Her oyun için ayrı, UTF-8 metin dosyası. |

### Soru dosyasının biçimi

Her satırda bir soru vardır: `seviye;sayı1;işlem;sayı2`

```
# ile başlayan satırlar okunmaz
1;47;+;24
1;93;-;43
2;15;*;8
2;48;/;12
```

Cevap dosyaya yazılmaz, program hesaplar. Seviye 1'de `+` ve `-`, Seviye 2'de `*` ve `/` kullanılır.
Sayılar -10000 ile 10000 arasında, bölmelerin sonucu tam sayı olmalıdır. Her seviyede en az 10 geçerli soru bulunmalıdır.

## Hata durumlarını deneme

| Denenecek durum | Beklenen sonuç |
|---|---|
| `sorular.txt` içine `2;8;/;0` satırını eklemek | Oyun başlarken satır numarasıyla "sıfıra bölme yapılamaz" uyarısı çıkar, satır atlanır. |
| Program açıkken, oyunu başlatmadan önce `exe`'nin yanındaki `Veriler\sorular.txt` dosyasını silmek | "Soru dosyası bulunamadı" mesajı çıkar, ana menüde kalınır. |
| Oyunda cevabı boş bırakmak ya da harf yazmak | Uyarı yazısı çıkar, soru değişmez. |
| Program kapalıyken `matematik_yarisi.db` yerine bir metin dosyası koymak | "Veritabanı açılamadı" mesajı çıkar, program kapanır. |

Silinen `sorular.txt` bir sonraki derlemede proje klasöründen yeniden kopyalanır.

Bütün kayıtları sıfırlamak için program kapalıyken `matematik_yarisi.db` dosyasını silmek yeterlidir.
