# Hafta 10 — Uygulama Haftası: Üs Raporu

## 1. Üç Katmanlı Yapay Zekâ Mimarisi

Üs senaryosunda ajan davranışı üç ayrık katmana bölünmüştür:

```mermaid
flowchart LR
    S["1. Algı (Vision)"] --> D["2. Karar (GuardFSM / Behavior Graph)"]
    D --> M["3. Hareket (Vehicle + SteeringBehaviors)"]
```

- **Algı (`Vision.cs`):** Görüş konisi, mesafe, Raycast engel kontrolü ve `LastSeenPos` hafızası.
- **Karar (`GuardFSM.cs` veya Unity Behavior Graph):** Devriye (`Patrol`), Takip (`Chase` / `RunAfter`) ve Arama (`Search`) seçimi.
- **Hareket (`Vehicle.cs` + `SteeringBehaviors.cs`):** `Seek`, `Pursuit`, `Arrive`, `Evade`, `Wander`.

---

## 2. `GuardFSM` ve Behavior Graph Karşılaştırması (Bölüm 8.1)

| Kriter | `GuardFSM` (Sonlu Durum Makinesi) | Unity Behavior Graph (Davranış Ağacı) |
|---|---|---|
| **Okunabilirlik (3 durum)** | Tek sınıfta çok sade ve hızlı takip edilebilir | Görsel ağaç sayesinde kod bilmeyen tasarımcılar için de açık |
| **Yeni davranış ekleme (örn. "Yardım Çağır")** | Mevcut durumların geçiş (`if/switch`) bloklarına dokunmak gerekir | Selector'a yeni bir dal (Sequence) eklemek yeterlidir; mevcut dallar bozulmaz |
| **Öncelik yönetimi** | Geçiş sırasını manuel `if` önceliğiyle kodlamak gerekir | Soldan sağa Selector önceliğiyle doğal olarak belirlenir |
| **Tekrar kullanılabilirlik** | Durum metotları genelde sınıfa sıkı bağlıdır | `PatrolAction`, `RunAfterAction`, `SearchAction` başka ajanlarda doğrudan kullanılabilir |
| **Hata ayıklama (Debug)** | Log / Inspector enum takibi | Çalışma zamanında hangi düğümün aktif olduğu grafikte canlı izlenir |

### Sonuç
Küçük ve sabit sayıda duruma sahip ajanlarda (`Runaway` gibi 2 durumlu ajanlar) **FSM** hafif ve yeterlidir; ancak devriye, takip, arama, alarm ve ekip koordinasyonu gibi büyüyen davranışlarda **Behavior Graph** bakım kolaylığı ve modülerlik açısından belirgin üstünlük sağlar.
