# Hafta 12 — Uygulama Etkinliği: Sürüye Kurt Girdi Raporu

## 1. Kurt (Wolf) FSM Durum Diyagramı ve Geçiş Tablosu (Adım 2)

```mermaid
stateDiagram-v2
    [*] --> Wander
    Wander --> Hunt : En yakın koyun <= huntDistance
    Hunt --> Wander : Koyun yendi veya menzilden çıktı
    Wander --> Flee : playerDistance < fearDistance
    Hunt --> Flee : playerDistance < fearDistance (Öncelikli)
    Flee --> Wander : playerDistance >= safeDistance
```

| Mevcut Durum | Tetikleyici Koşul | Hedef Durum | Uygulanan Steering |
|---|---|---|---|
| `Wander` | `playerDistance < fearDistance` | `Flee` | `Flee(player)` |
| `Wander` | En yakın koyun `<= huntDistance` | `Hunt` | `Pursuit(targetSheep)` |
| `Hunt` | `playerDistance < fearDistance` | `Flee` | `Flee(player)` |
| `Hunt` | Koyun yendi (`<= eatDistance`) veya kaçtı | `Wander` | `Wander` |
| `Flee` | `playerDistance >= safeDistance` | `Wander` | `Wander` |

### Yansıtma Soruları
1. **Neden `Flee` geçişi `Hunt` ve `Wander`'dan önce kontrol edilir?**  
   Hayatta kalma önceliği gereği çoban (oyuncu) yaklaştığında kurt avı bırakıp hemen kaçmalıdır; aksi hâlde oyuncu yanındayken koyun yemeye devam ederdi.
2. **`fearDistance` ile `safeDistance` neden farklı (histerezis) seçilir?**  
   Tek eşik kullanılırsa kurt tam sınırda sürekli `Flee <-> Wander` arasında titrer. `safeDistance > fearDistance` aralığı kararlı geçiş sağlar.

---

## 2. Sürü Ağırlık Deneyi (Adım 5)

| Deney | `separation` | `alignment` | `cohesion` | `wolfFlee` | Gözlemlenen Sürü Davranışı |
|---|---|---|---|---|---|
| **A (Dengeli)** | `1.8` | `1.0` | `1.0` | `3.2` | Sürü bütün kalır, kurt yaklaşınca topluca yarılıp tekrar birleşir |
| **B (Yüksek Separation)** | `4.5` | `1.0` | `1.0` | `3.2` | Koyunlar birbirinden çok uzaklaşır, ağıla toplamak zorlaşır |
| **C (Yüksek Cohesion)** | `0.8` | `1.0` | `3.5` | `3.2` | Koyunlar tek noktada sıkışıp topaklanır, kurt tek hamlede çok koyun yakalar |
| **D (Düşük Wolf Flee)** | `1.8` | `1.0` | `1.0` | `0.8` | Sürü kurttan yeterince hızlı kaçamaz, `wolf.eaten` hızla artar |

### Yorumlar
1. **En oynanabilir denge:** Deney **A** (`separation = 1.8`, `alignment = 1.0`, `cohesion = 1.0`, `wolfFlee = 3.2`) hem çobanın sürüyü yönlendirmesine hem de kurdun sürüyü dağıtmasına izin verir.
2. **İki farklı tehdit (Çoban vs Kurt):** `wolfFleeWeight > playerFleeWeight` seçilmesi, koyunların çobandan hafifçe güdülürken kurttan panikle kaçmasını doğal kılar.
3. **Boids + FSM birleşimi:** Koyunlar basit yerel kurallarla (Boids) karmaşık sürü davranışı üretirken, kurt 3 durumlu FSM ile stratejik av/kaçış kararları verir.
