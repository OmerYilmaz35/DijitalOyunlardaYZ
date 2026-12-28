# Dijital Oyunlarda Yapay Zekâ — Haftalık Çalışmalar (Hafta 1–10)

Bu depo, **Dijital Oyunlarda Yapay Zekâ** dersinin haftalık uygulamalarını, bonus görevlerini, Unity 6 (`6000.2.12f1`) sahnelerini, deney ölçümlerini ve ekran görüntülerini içerir.

## Haftalık İçerik Tablosu

| Hafta | Konu / Ödev | Tür | Rapor / Doküman | Öne Çıkanlar & Bonuslar |
|---|---|---|---|---|
| **Hafta 1** | [Görüş ve Yön Fonksiyonları](Hafta1-GorusVeYon/) | C# Konsol | [README](Hafta1-GorusVeYon/README.md) | `Vector2D`, kareköksüz/acos'suz `IsInFov`, `SideOf`, 10/10 test |
| **Hafta 2** | [Akıllı Kule (Kestirim & Balistik)](Hafta2-AkilliKule/) | C# Konsol | [README](Hafta2-AkilliKule/README.md) | Kesin/yaklaşık kestirim, 2B balistik, 6 senaryo + **3B `Vector3D` ek görevi** |
| **Hafta 3** | [Gözcü](Hafta3-Gozcu/) | Unity 6 (URP) | [README](Hafta3-Gozcu/README.md) | Arazi, `CharacterController`, New Input System, `Gozcu.cs` + **Tarama, Yükseklik Tuzağı, Takip (+10)** |
| **Hafta 4** | [Dağ Yolu A*](Hafta4-DagYolu/) | Unity 6 (URP) | [RAPOR](Hafta4-DagYolu/RAPOR.md) | Eğim maliyeti, 8 komşuluk, köşe kesmeme, Oktil vs Manhattan + **MinHeap, Yokuş Yukarı, Yol Düzeltme** |
| **Hafta 5** | [Köşe Noktaları](Hafta5-KoseNoktalari/) | Unity 6 (URP) | [RAPOR](Hafta5-KoseNoktalari/RAPOR.md) | `W0–W8` + `K1–K4` (13 düğüm, 18,5 m), Ping-Pong devriye + **Yol Yumuşatma (+10)** |
| **Hafta 6** | [Kestirme mi, Güvenli Yol mu?](Hafta6-KestirmeMiGuvenliYolMu/) | Unity 6 (AI Nav 2.0) | [RAPOR](Hafta6-KestirmeMiGuvenliYolMu/RAPOR.md) | `Camur` & `SigSu`, `NavMeshLink`, `SlidingDoor` (Carve), 3 ayar + **Çamurda Yavaşlama (+10)** |
| **Hafta 7** | [Sesi Duyan Bekçi (FSM)](Hafta7-SesiDuyanBekci/) | Unity 6 (AI Nav 2.0) | [RAPOR](Hafta7-SesiDuyanBekci/RAPOR.md) | 5 durumlu State deseni (`Araştır` dahil), New Input System `MakeNoise (N)`, diyagram & geçiş tablosu |
| **Hafta 9** | [Davranış Ağaçları & Steering](Hafta9-DavranisAgaclariVeSteering/) | Unity 6 (Behavior) | [RAPOR](Hafta9-DavranisAgaclariVeSteering/RAPOR.md) | `Vehicle`, `SteeringBehaviors` (Seek/Flee/Arrive/Pursuit/Evade/Wander), `GuardSenses` + 6 Behavior Graph düğümü |
| **Hafta 10** | [Uygulama Haftası: Üs](Hafta10-UygulamaUs/) | Unity 6 (Behavior) | [RAPOR](Hafta10-UygulamaUs/RAPOR.md) | `PatrolRoute`, `Vision`, `GuardFSM`, `Runaway`, `GameLoop` + 5 Behavior Graph düğümü & FSM karşılaştırması |
| **Hafta 12** | [Sürüye Kurt Girdi](Hafta12-SuruyeKurtGirdi/) | Unity 6 (Boids+FSM) | [RAPOR](Hafta12-SuruyeKurtGirdi/RAPOR.md) | `FlockManager`, `FlockAgent` (kurt/oyuncu Flee), `Pen`, 3 durumlu `Wolf` FSM, `HerdGame` & ağırlık deneyi |

---

## Sahne Önizlemeleri (Unity 6)

![Hafta 3 Gözcü](Hafta3-Gozcu/Screenshots/Hafta3_Sahne.png)

![Hafta 4 Dağ Yolu](Hafta4-DagYolu/Screenshots/Hafta4_DagYolu.png)

![Hafta 5 Köşe Noktaları](Hafta5-KoseNoktalari/Screenshots/Hafta5_Sahne.png)

![Hafta 6 Ayar 1](Hafta6-KestirmeMiGuvenliYolMu/Screenshots/Ayar1_LinkAcik_Camur1.png)

![Hafta 6 Ayar 2](Hafta6-KestirmeMiGuvenliYolMu/Screenshots/Ayar2_LinkKapali_Camur2.png)

![Hafta 6 Ayar 3](Hafta6-KestirmeMiGuvenliYolMu/Screenshots/Ayar3_LinkKapali_Camur5.png)

![Hafta 7 Devriye](Hafta7-SesiDuyanBekci/Screenshots/Hafta7_1_Devriye.png)

![Hafta 7 Araştır](Hafta7-SesiDuyanBekci/Screenshots/Hafta7_2_Arastir.png)

![Hafta 7 Kovala](Hafta7-SesiDuyanBekci/Screenshots/Hafta7_3_Kovala.png)

---

## Çalıştırma
- **Hafta 1–2:** İlgili klasörde `dotnet run` çalıştırın.
- **Hafta 3–12:** İlgili hafta klasörünü **Unity Hub (Unity 6 / 6000.2.12f1)** ile açıp `Assets/Scripts/` veya `Assets/Scenes/` içeriğini çalıştırabilirsiniz.

