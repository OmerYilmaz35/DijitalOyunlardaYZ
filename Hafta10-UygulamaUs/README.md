# Hafta 10 — Uygulama Haftası: Üs

Bu proje, **Dijital Oyunlarda Yapay Zekâ** dersi 10. hafta uygulaması kapsamında üs sahnesindeki bekçi (FSM ve Behavior Graph), kaçak (`Runaway`) ve oyun döngüsü (`GameLoop`) bileşenlerini içerir.

## İçerik
- `Assets/Scripts/PatrolRoute.cs`: Döngüsel devriye rotası ve Gizmos görselleştirmesi.
- `Assets/Scripts/Vision.cs`: Görüş konisi, Raycast engel kontrolü ve son görülen konum hafızası.
- `Assets/Scripts/GuardFSM.cs`: 3 durumlu (`Patrol`, `Chase`, `Search`) klasik FSM bekçi.
- `Assets/Scripts/Runaway.cs`: Tehditten `Evade`/`Flee` ile kaçan, güvendeyken `Wander` yapan ajan.
- `Assets/Scripts/GameLoop.cs`: Yakalanma ve çıkış noktasına ulaşma kazanma/kaybetme döngüsü.
- `Assets/Scripts/Nodes/`: `CanSeeCondition`, `HasLastSeenCondition`, `PatrolAction`, `RunAfterAction`, `SearchAction`.
- `RAPOR.md`: 3 katmanlı mimari ve `GuardFSM` vs Behavior Graph karşılaştırması.
