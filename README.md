# YMH219-FlappyBird

Windows Forms üzerinde geliştirilmiş Flappy Bird benzeri masaüstü oyunu. Kuş Space / Yukarı tuşu ile zıplar, yer çekimi ile düşer; borular sağdan sola akar. Engel veya zemine çarpınca oyun durur.

**Öğrenci:** Sıla Ağgül  
**Öğrenci No:** 250541020  
**Ders:** Nesne Tabanlı Programlama (YMH 219)

## Kullanılan teknolojiler

- C# / .NET 8
- Windows Forms
- Visual Studio 2022

Harici NuGet paketi yoktur.

## Temel özellikler

- `Bird`, `Pipe`, `GameEngine`, `HighScoreStore` sınıfları ile nesne tabanlı oyun durumu
- Timer ile oyun döngüsü (20 ms)
- En az iki (üç) boru; ekran dışına çıkanlar yeniden konumlanır
- Skor, hız (her 5 puanda artar) ve rekor
- Game Over ekranı ve **Yeni Oyun**
- Rekor `%LocalAppData%\YMH219-FlappyBird\highscore.txt` dosyasında saklanır

## Kurulum ve çalıştırma

1. Windows bilgisayarda [Visual Studio 2022](https://visualstudio.microsoft.com/) ve **.NET masaüstü geliştirme** iş yükünü kurun.
2. `YMH219-FlappyBird.sln` dosyasını açın.
3. Başlangıç projesi `FlappyBird` olsun.
4. F5 ile çalıştırın.
5. **Space** veya **Yukarı** tuşu ile zıplayın / başlatın. Game Over sonrası Enter veya **Yeni Oyun**.

Komut satırından:

```powershell
dotnet restore
dotnet run --project FlappyBird
```

> Bu uygulama `net8.0-windows` hedefler. macOS/Linux üzerinde WinForms çalışmaz.

## Ekran görüntüleri

### Oyun

<img width="472" height="671" alt="WhatsApp Image 2026-11-27 at 21 02 54 2" src="https://github.com/user-attachments/assets/c99f6efd-0889-4066-830b-4d08aea0f937" />


### Game Over

<img width="475" height="666" alt="WhatsApp Image 2026-11-27 at 21 02 53 2" src="https://github.com/user-attachments/assets/f42cccc1-0243-40f3-8602-f5d6b45a596d" />


## Bilinen sınırlamalar

- Grafikler GDI+ ile çizilir; harici sprite paketi yoktur.
- Ses efekti eklenmemiştir.
- Çarpışma, kuşun dikdörtgen sınır kutusuna göredir.

## Geliştirme notları

Oyun mantığı formdan ayrı `Game` klasöründedir. Form yalnızca çizim, zamanlayıcı ve klavye olaylarını bağlar.
