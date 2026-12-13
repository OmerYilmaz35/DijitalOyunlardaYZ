# Hafta 1 Ödevi — Görüş ve Yön Fonksiyonları

**Ders:** Dijital Oyunlarda Yapay Zekâ  
**Konu:** Oyun YZ'sinin Matematiği (`Vector2D`, görüş konisi, nokta ve çapraz çarpım)

## İçerik
- `Vector2D.cs`: 2B vektör yapısı (`Length`, `LengthSq`, `Dot`, `Cross`, `Normalized`, `+`, `-`, `*`).
- `VisionAndDirection.cs`:
  - `IsInFov(agent, heading, target, fovDeg, range)`: **Karekök (`Math.Sqrt`) ve `Math.Acos` kullanmadan**, kare mesafe (`distSq <= range^2`) ve kosinüs eşiği (`dot^2 >= cos^2(fov/2) * |heading|^2 * |toTarget|^2`) ile görüş konisi kontrolü.
  - `SideOf(agent, heading, target)`: 2B çapraz çarpım ile yön testi (`+1` sol, `-1` sağ, `0` aynı doğrultu).
- `Program.cs`: Laboratuvar doğrulama soruları + sınır açıları dahil **10 test durumu**.

## Çalıştırma
```bash
dotnet run
```
(Alternatif olarak .NET Framework `csc.exe` ile de derlenebilir: `csc /out:Hafta1.exe Vector2D.cs VisionAndDirection.cs Program.cs && Hafta1.exe`)
