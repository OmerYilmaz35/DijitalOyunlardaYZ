# Hafta 7 Ödevi — Sesi Duyan Bekçi (FSM) Raporu

**Ders:** Dijital Oyunlarda Yapay Zekâ  
**Ödev:** 5 Durumlu Sonlu Durum Makinesi (`Devriye`, `Kovala`, `Ara`, `Kapıda Bekle`, `Araştır`)

## 1. Beş Durumlu Durum Diyagramı (Kodla Birebir Uyumlu)
```mermaid
stateDiagram-v2
    note right of Kovala
        Global Durum (GuardGlobal - her karede önce çalışır):
        Herhangi bir durumdan (Kovala hariç)
        oyuncu görüldü → Kovala
    end note

    [*] --> Devriye: Oyun başlar (Yeşil, 2 m/sn)

    Devriye --> KapıdaBekle: Kapı kapalı ve < 2.5 m
    Devriye --> Araştır: Ses duyuldu (< 8 m)

    Kovala --> Ara: Oyuncu > 1 sn görünmüyor

    Ara --> KapıdaBekle: Kapı kapalı ve < 2.5 m
    Ara --> Araştır: Ses duyuldu (< 8 m)
    Ara --> Devriye: Son görülen noktada 5 sn bakındı

    Araştır --> KapıdaBekle: Kapı kapalı ve < 2.5 m
    Araştır --> Devriye: Ses noktasında 3 sn bakındı

    KapıdaBekle --> Devriye: Kapı açıldı (önceki = Devriye)
    KapıdaBekle --> Ara: Kapı açıldı (önceki = Ara)
    KapıdaBekle --> Araştır: Kapı açıldı (önceki = Araştır)
```

### Durum Renkleri ve Aşamaları
| Durum | Renk | Enter | Execute | Exit |
|---|---|---|---|---|
| **Devriye** | Yeşil (`Color.green`) | Sıradaki noktayı hedef al | Kapı engel mi? Vardıysa sonraki nokta | — |
| **Kovala** | Kırmızı (`Color.red`) | Hızı 4 m/sn yap | Son görülen noktaya git; >1 sn kayıpsa Ara | Hızı 2 m/sn'ye geri al |
| **Ara** | Sarı (`Color.yellow`) | Son görülen noktaya git, 5 sn sayaç | Kapı engel mi? Vardıysa dönerek bakın; 5 sn → Devriye | — |
| **Araştır** | Camgöbeği (`Color.cyan`) | Hızı 2.5 m/sn yap, ses noktasına git, 3 sn sayaç | Kapı engel mi? Vardıysa dönerek bakın; 3 sn → Devriye | Hızı 2 m/sn'ye geri al |
| **Kapıda Bekle** | Gri (`Color.gray`) | `Agent.isStopped = true` | Kapı açıldıysa `RevertToPreviousState()` | `Agent.isStopped = false` |

## 2. Güncellenmiş Geçiş Tablosu (3.2 + `Araştır` Satırları)
| Mevcut durum | Koşul / Olay | Sonraki durum |
|---|---|---|
| Herhangi biri (`Kovala` hariç) | Oyuncu görüldü (`GuardGlobal`) | **Kovala** |
| Devriye | Kapı kapalı ve kapıya 2,5 m'den yakın | **Kapıda Bekle** |
| **Devriye** | **Oyuncu ses çıkardı (`N`) ve mesafe ≤ 8 m** | **Araştır** |
| Kovala | Oyuncu 1 sn'den uzun süredir görünmüyor | **Ara** |
| Kovala | Oyuncu ses çıkardı (`N`) | *(Görmezden gelinir — Kovala'da kalır)* |
| Ara | Kapı kapalı ve kapıya 2,5 m'den yakın | **Kapıda Bekle** |
| **Ara** | **Oyuncu ses çıkardı (`N`) ve mesafe ≤ 8 m** | **Araştır** |
| Ara | Son görülen noktaya vardı ve 5 sn bakındı | **Devriye** |
| **Araştır** | **Kapı kapalı ve kapıya 2,5 m'den yakın** | **Kapıda Bekle** |
| **Araştır** | **Ses noktasına vardı ve 3 sn bakındı** | **Devriye** |
| Kapıda Bekle | Kapı açıldı | **Önceki durum (`Devriye`, `Ara` ya da `Araştır`)** |

## 3. Örnek Konsol Günlüğü ve Ekran Görüntüsü Kontrol Listesi
Unity'de Play'e basıp duvarın arkasındayken (bekçiye < 8 m mesafede) `N` tuşuna bastığınızda beklenen Console çıktısı:
```text
[0.0 sn] - → Devriye
[4.2 sn] Oyuncu ses çıkardı: (11.20, 1.00, 11.50)
[4.2 sn] Devriye → Araştır
[9.8 sn] Araştır → Devriye
```
*(Eğer bekçi `Araştır` sırasında oyuncuyu görürse: `[6.5 sn] Araştır → Kovala` satırı otomatik basılır.)*

### Ekran Görüntüleri (Unity 6)
1. **Devriye (Yeşil):**
![Devriye](Screenshots/Hafta7_1_Devriye.png)

2. **Araştır (Camgöbeği — ses duyulunca ses noktasına yöneldi):**
![Araştır](Screenshots/Hafta7_2_Arastir.png)

3. **Kovala (Kırmızı — oyuncuyu görünce global kural devreye girdi):**
![Kovala](Screenshots/Hafta7_3_Kovala.png)

## 4. Kısa Cevap: `Araştır`'ı Ayrı Bir Durum Yapmak Yerine `Ara` Durumunu Kullanabilir Miydiniz?
Evet, teorik olarak ses noktası `lastSeenPosition` alanına yazılıp `GuardSearch` durumu yeniden kullanılabilirdi; ancak bu tasarımın belirgin bir avantajı ve dezavantajı vardır:
- **Avantajı:** Yeni bir durum sınıfı, yeni bir renk ve yeni geçiş satırları yazmaya gerek kalmaz; kod miktarı ve sınıf sayısı azalır, iki benzer "noktaya git ve etrafına bakın" davranışı tek yerde toplanır.
- **Dezavantajı:** `Ara` (5 sn, görme sonrası yüksek alarm) ile `Araştır` (3 sn, ses sonrası şüphe) arasındaki farklı süre, hız, animasyon/renk ve ses efektleri tek sınıfın içine `bool cameFromNoise` gibi bayraklar ve `if` dalları eklenmesine yol açar; bu da 2. bölümde kurtulmaya çalıştığımız bayrak karmaşasını durum içine geri taşır ve oyuncuya bekçinin "beni gördü mü yoksa sadece ses mi duydu?" geri bildirimini vermeyi zorlaştırır.
