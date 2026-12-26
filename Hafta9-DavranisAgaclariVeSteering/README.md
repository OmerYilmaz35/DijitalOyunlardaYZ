# Hafta 9 — Davranış Ağaçları (Behavior Trees) ve Steering

Bu proje, **Dijital Oyunlarda Yapay Zekâ** dersi 9. hafta uygulaması kapsamında Craig Reynolds **Steering** davranışlarını ve **Unity Behavior Graph** düğümlerini bir araya getirir.

## İçerik
- `Assets/Scripts/Vehicle.cs`: Kütle, maksimum hız ve maksimum kuvvet tabanlı ajan hareket motoru.
- `Assets/Scripts/SteeringBehaviors.cs`: `Seek`, `Flee`, `Arrive`, `Pursuit`, `Evade`, `Wander`.
- `Assets/Scripts/GuardSenses.cs`: Görüş konisi, duvar engel kontrolü (Raycast) ve son görülen konum hafızası.
- `Assets/Scripts/Billboard.cs` & `PlayerMove.cs`: Kamera odaklı durum etiketi ve oyuncu kontrolü.
- `Assets/Scripts/Nodes/`: `SayAction`, `WanderAction`, `SeesTargetCondition`, `ChaseAction`, `RemembersLastSeenCondition`, `GoToLastSeenAction`.
- `RAPOR.md`: Davranış ağacı izleme tablosu ve Adım 7 steering deney sonuçları.

## Kurulum
Unity 6 projesinde Package Manager üzerinden `com.unity.behavior` paketini ekledikten sonra `Assets/Scripts/` klasörünü sahneye bağlayarak çalıştırabilirsiniz.
