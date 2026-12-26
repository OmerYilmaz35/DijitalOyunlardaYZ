# Hafta 9 — Davranış Ağaçları (Behavior Trees) ve Otonom Hareket (Steering) Raporu

## 1. Davranış Ağacı İzleme Tablosu (Bölüm 2.5)

Bekçi davranış ağacı yapısı:

```mermaid
flowchart TD
    Root["Selector (Kök)"] --> SeqChase["Sequence (Kovala)"]
    Root --> SeqSearch["Sequence (Son Konumu Ara)"]
    Root --> ActWander["Action: Wander"]

    SeqChase --> C1["Condition: SeesTarget"]
    SeqChase --> A1["Action: Say('Gördüm!')"]
    SeqChase --> A2["Action: Chase (Pursuit)"]

    SeqSearch --> C2["Condition: RemembersLastSeen"]
    SeqSearch --> A3["Action: Say('Nereye gitti?')"]
    SeqSearch --> A4["Action: GoToLastSeen (Arrive)"]
```

| Adım | Sahne Durumu | `SeesTarget` | `RemembersLastSeen` | Çalışan Dal / Düğüm | Dönen Durum |
|---|---|---|---|---|---|
| 1 | Oyuncu görüş dışında, hafıza boş | `Failure` | `Failure` | `WanderAction` | `Running` |
| 2 | Oyuncu görüş konisine girdi | `Success` | `Success` | `SeqChase -> ChaseAction` | `Running` |
| 3 | Oyuncu duvar arkasına geçti (hafıza aktif) | `Failure` | `Success` | `SeqSearch -> GoToLastSeenAction` | `Running` |
| 4 | Ajan son görülen noktaya ulaştı | `Failure` | `Success -> temizlenir` | `GoToLastSeenAction` | `Success` |
| 5 | Sonraki tick: oyuncu hâlâ yok | `Failure` | `Failure` | `WanderAction` | `Running` |

---

## 2. Steering Davranışları Karşılaştırma Deneyi (Adım 7)

Test ortamı: 20×20 m düz arena, `Vehicle` (`maxSpeed = 6`, `maxForce = 12`, `mass = 1`), oyuncu hızı `7 m/s`.

| Deney | Davranış | Hedef Türü | Gözlemlenen Hareket Profili | Yaklaşma / Kaçma Kalitesi |
|---|---|---|---|---|
| **A** | `Seek` | Sabit nokta | Hedefe tam hızla gider, hedefi aşıp etrafında salınır (overshoot) | Yüksek hız, durma kontrolü yok |
| **B** | `Arrive` | Sabit nokta (`slowRadius = 3`) | 3 m içine girince doğrusal yavaşlar, `stopRadius = 0.25` içinde tam durur | Doğal ve salınımsız duruş |
| **C** | `Flee` | Yaklaşan tehdit (`panicDistance = 10`) | 10 m içinde ters yönde tam hızla uzaklaşır; menzil dışında durulur | Net tepki, köşelerde sıkışabilir |
| **D** | `Pursuit` | Hareketli oyuncu | Oyuncunun hız vektörüne göre `lookAhead` kadar önüne yönelerek yolunu keser | `Seek`'e göre çok daha kısa yakalama süresi |
| **E** | `Evade` | Hareketli takipçi | Takipçinin gelecekteki konumundan kaçarak yan manevra yapar | `Flee`'den daha erken ve akıllı kaçış |
| **F** | `Wander` | Öndeki hayali çember (`r = 1.2`, `d = 2.5`) | Ani dönüşler olmadan akıcı, organik devriye/gezinme eğrileri çizer | Doğal canlı hareketi |

### Yorum Soruları ve Yanıtlar
1. **Neden sabit hedeflerde `Seek` yerine `Arrive` tercih edilir?**  
   `Seek` hedefe yaklaşırken hızı düşürmediği için atalet nedeniyle hedefi aşar ve sürekli geri dönerek titreme/salınım oluşturur. `Arrive`, yavaşlama yarıçapı içinde hedef hızı mesafeyle orantılı azaltarak pürüzsüz duruş sağlar.
2. **`Pursuit` hangi durumda `Seek`'ten belirgin şekilde üstündür?**  
   Hedef ajanla dik veya çapraz açıda hızlı hareket ederken `Seek` her zaman hedefin *arkasından* koşar; `Pursuit` ise `lookAhead = distance / (v_agent + v_target)` öngörüsüyle kesişme noktasına yönelir.
3. **`maxForce` düşük, `mass` yüksek olursa hareket nasıl değişir?**  
   İvme $a = F / m$ küçüleceği için ajan geniş dönüş yarıçapıyla, ağır bir araç veya gemi gibi geç tepki verir.
4. **`Wander` neden doğrudan rastgele yön seçmekten daha doğaldır?**  
   Her karede rastgele yön seçmek titrek (jittery) hareket üretir. Ajanın önündeki çember üzerinde küçük açısal değişimlerle hedef güncellemek süreklilik sağlar.
5. **Davranış Ağacı + Steering birleşiminin avantajı nedir?**  
   Davranış Ağacı *karar verme* katmanını (ne yapılacağını), Steering ise *hareket* katmanını (nasıl gidileceğini) ayırarak modüler ve kolay genişletilebilir bir yapay zekâ mimarisi sunar.
