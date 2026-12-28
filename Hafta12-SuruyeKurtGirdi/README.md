# Hafta 12 — Uygulama Etkinliği: Sürüye Kurt Girdi

Bu proje, **Dijital Oyunlarda Yapay Zekâ** dersi 12. hafta etkinliği kapsamında Boids sürü davranışı (`FlockManager`, `FlockAgent`), ağıl kurtarma mekaniği (`Pen`), 3 durumlu FSM kurt (`Wolf`) ve oyun döngüsünü (`HerdGame`) içerir.

## İçerik
- `Assets/Scripts/FlockManager.cs` & `FlockAgent.cs`: Separation, Alignment, Cohesion + Oyuncu ve Kurt Flee.
- `Assets/Scripts/Pen.cs`: Ağıl yarıçapı içine giren koyunları kurtarma (`saved++`).
- `Assets/Scripts/Wolf.cs`: `Wander`, `Hunt` (`Pursuit`), `Flee` (öncelikli kaçış + histerezis) FSM.
- `Assets/Scripts/HerdGame.cs`: Hedef koyun sayısı, süre ve yenilen koyun sınırı kontrolü.
- `RAPOR.md`: Kurt FSM diyagramı, 5 satırlı geçiş tablosu ve ağırlık deneyi sonuçları.
