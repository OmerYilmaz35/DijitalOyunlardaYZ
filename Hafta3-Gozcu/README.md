# Hafta 3 Ödevi — Gözcü (Unity 6)

**Ders:** Dijital Oyunlarda Yapay Zekâ  
**Konu:** Unity'de 3B Dünya: Arazi (Terrain), New Input System, Hareket ve Görüş Konisi

![Hafta 3 Gözcü Sahnesi](Screenshots/Hafta3_Sahne.png)

> Hazır sahne: `Assets/Scenes/Hafta3_Gozcu.unity` (Unity 6'da doğrudan açılıp `Play`'e basılabilir).

## Karakter Hareket Seçimi Gerekçesi
Oyuncu hareketi için **`CharacterController`** (`CCHareket.cs`) tercih edilmiştir:
- Oyuncu girdisine anında ve keskin tepki verir (kayma/itme belirsizliği yoktur).
- Eğim sınırı (`Slope Limit = 45°`) ve basamak çıkma (`Step Offset = 0.3 m`) hazır gelir.
- Sonraki haftalarda `NavMeshAgent` ile birlikte çalışmaya ve kontrol edilmeye doğrudan uygundur.

## Dosyalar
- `Assets/Scripts/Hareket.cs`: Kameraya göre yatay yön hesabı ve çapraz hız sınırlama (`ClampMagnitude`).
- `Assets/Scripts/CCHareket.cs`: New Input System (`Player/Move`, `Jump`, `Sprint`) + Euler yerçekimi.
- `Assets/Scripts/TakipKamerasi.cs`: `LateUpdate` içinde kare hızından bağımsız yumuşatma (`1 - e^(-k·Δt)`) + `SphereCast` engel önlemi.
- `Assets/Scripts/AraziSondasi.cs`: Arazi yüksekliği, normali ve eğim sorgusu.
- `Assets/Scripts/Gozcu.cs`:
  - Kendi nokta çarpım hesabıyla görüş konisi (`GorusKonisinde`),
  - `Physics.Linecast` ile görüş hattı (`GorusHattiAcik`),
  - `Vector3.Cross(...).y` ile sağ/sol bildirimi ve yeşil/kırmızı renk geri bildirimi,
  - `OnDrawGizmos` ile menzil küresi ve koni kenarları,
  - **Ek Görevler (+10):** Tarama (`±60°`, `30°/s`), Yükseklik Tuzağı (yatay `90°`, dikey `±30°`), Takip (görünce oyuncuya dönme, 2 sn kayıpta taramaya dönüş).
- `Assets/Editor/Hafta3SceneSetup.cs`: Tek tıkla tüm sahneyi kuran Editor betiği.

## Unity 6'da Kurulum
1. Unity Hub'dan **Universal 3D (URP)** şablonuyla yeni bir Unity 6 projesi açın.
2. Bu klasördeki `Assets/` içeriğini projenizin `Assets/` klasörüne kopyalayın.
3. Üst menüden **`Odev > Hafta 3 - Gozcu Sahnesini Kur`** seçeneğine tıklayın.
4. `Play`'e basın ve 1–2 dakikalık ekran videosunda şunları gösterin:
   - Gözcünün tarama yapması ve Gizmos çizgileri,
   - Oyuncunun görüş konisine girince gözcünün kırmızıya dönmesi, Console'da sağ/sol yazması ve oyuncuyu takip etmesi,
   - Tepenin/ağacın arkasına saklanınca tekrar yeşile dönüp 2 sn sonra taramaya geçmesi.
