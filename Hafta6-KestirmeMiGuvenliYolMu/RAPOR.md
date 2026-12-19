# Hafta 6 Ödevi — Kestirme mi, Güvenli Yol mu? Raporu

**Ders:** Dijital Oyunlarda Yapay Zekâ  
**Ödev:** AI Navigation 2.0 ile Maliyetli Alanlar, `NavMeshLink`, `NavMeshObstacle` ve Rota Seçimi

## 1. Sahne Düzeni ve Üç Rota
20×20 m arenada NPC `(6.5, 0.5, 13.5)` noktasından hedefe `(17.5, 0.5, 9.5)` ulaşmak için üç alternatif rotaya sahiptir:
- **Rota A (Üst — Çamur):** U engelinin üstünden geçer. İçinde **6 m `Camur`** (`NavMeshModifierVolume`, User 3) bulunur. Toplam uzunluk: **16,21 m** (10,21 m normal + 6 m çamur).
- **Rota B (Alt — Kapı + Sığ Su):** U engelinin altından geçer. İçinde hareketli **`Kapi`** (`NavMeshObstacle`, Carve açık) ve **4 m `SigSu`** (`NavMeshModifierVolume`, User 4) bulunur. Toplam uzunluk: **22,40 m** (18,40 m normal + 4 m sığ su).
- **Rota C (Orta — Atlama Bağlantısı):** U'nun sırt duvarının üstünden **3 m `NavMeshLink`** (`Jump` alanı) ile parabol çizerek atlar (`JumpLinkTraverser`). Toplam uzunluk: **12,52 m** (9,52 m normal + 3 m Jump).

```mermaid
flowchart LR
    N["NPC (6.5, 13.5)"] -->|Rota A: 10.21m normal + 6m Camur| P["Hedef (17.5, 9.5)"]
    N -->|Rota B: 18.40m normal + 4m SigSu + Kapi| P
    N -->|Rota C: 9.52m normal + 3m Jump Link| P
```

## 2. Elle Maliyet Hesabı (Bölüm 5.2 Formülü)
Her rota için $g(\text{rota}) = \sum_i L_i \cdot c_i$:
- **$g(A) = 10{,}21 \cdot 1 + 6 \cdot c_{\text{camur}} = 10{,}21 + 6 \cdot c_{\text{camur}}$**
- **$g(B) = 18{,}40 \cdot 1 + 4 \cdot c_{\text{sigsu}} = 18{,}40 + 4 \cdot c_{\text{sigsu}}$** (Kapı açıkken)
- **$g(C) = 9{,}52 \cdot 1 + 3 \cdot c_{\text{jump}} = 9{,}52 + 3 \cdot c_{\text{jump}}$** (Bağlantı açıkken)

## 3. Üç Farklı Maliyet Ayarı Tablosu (Unity 6 Gerçek Ölçümler)
*(Kapı açık; $c_{\text{sigsu}} = 2$ sabit, elle $g(B) = 26{,}40$)*

| Ayar | Parametreler | Elle Tahminler | Tahmini Seçim | Unity'nin Seçtiği Rota | Unity Uzunluk | Unity Maliyet |
|---|---|---|---|---|---|---|
| **Ayar 1** | Bağlantı **açık**, `Jump = 2`, `Camur = 1`, `SigSu = 2` | $g(A)=16{,}21$, $g(B)=26{,}40$, $g(C)=15{,}52$ | **C (Atlama)** | **C (Orta — Atlama Bağlantısı)** | **12,52 m** | **15,52** *(Jump×2 dahil)* |
| **Ayar 2** | Bağlantı **kapalı**, `Camur = 2`, `SigSu = 2` | $g(A)=22{,}21$, $g(B)=26{,}40$ | **A (Çamur)** | **A (Üst — Çamur)** | **16,11 m** | **22,11** |
| **Ayar 3** | Bağlantı **kapalı**, `Camur = 5`, `SigSu = 2` | $g(A)=40{,}21$, $g(B)=26{,}40$ | **B (Sığ Su + Kapı)** | **B (Alt — Sığ Su & Kapı)** | **22,15 m** | **26,24** |

### Ekran Görüntüleri
**Ayar 1 — Rota C (Atlama Bağlantısı):**
![Ayar 1 - Rota C](Screenshots/Ayar1_LinkAcik_Camur1.png)

**Ayar 2 — Rota A (Çamur):**
![Ayar 2 - Rota A](Screenshots/Ayar2_LinkKapali_Camur2.png)

**Ayar 3 — Rota B (Sığ Su + Kapı):**
![Ayar 3 - Rota B](Screenshots/Ayar3_LinkKapali_Camur5.png)

## 4. Rota Değişimi Eşik Değeri Hesabı
Bağlantı kapalı ve $c_{\text{sigsu}} = 2$ iken NPC'nin Rota A'dan Rota B'ye geçmesi için $g(A) > g(B)$ olmalıdır:
$$10{,}21 + 6 \cdot c_{\text{camur}} > 26{,}40 \implies 6 \cdot c_{\text{camur}} > 16{,}19 \implies c_{\text{camur}} > 2{,}70$$
Dolayısıyla çamur maliyeti **$2{,}70$** değerini aştığında NPC çamurdan vazgeçip Sığ Su + Kapı rotasını (B) seçer (Ayar 2'de `2 < 2,70` iken A seçildi; Ayar 3'te `5 > 2,70` iken B seçildi). Benzer şekilde bağlantı açık ve $c_{\text{camur}} = 1$ iken $g(C) > g(A)$ eşiği:
$$9{,}52 + 3 \cdot c_{\text{jump}} > 16{,}21 \implies c_{\text{jump}} > 2{,}23$$

## 5. Oyuncu Deneyimi Yorumu
Oyuncuya en "akıllı" görünen düzen **Ayar 3 (`Camur = 5`, `SigSu = 2`) ile Kapı etkileşiminin birleşimidir**: NPC normalde derin çamura saplanmak yerine uzun ama güvenli alt rotayı (B) seçer; oyuncu `K` tuşuyla kapıyı kapattığında `NavMeshObstacle` ağı oyar ve NPC takılıp kalmadan anında çamurdan dolanma (A) kararına geçer. Oyuncu bu sayede kendi hamlesinin (kapıyı kapatmanın) yapay zekânın kararını gerçekten değiştirdiğini görür ve dünyayı canlı hisseder.

## 6. Ek Görev (+10): Çamurda Gerçek Yavaşlama
`NpcNavChase.cs` içinde `NavMesh.SamplePosition` + `AreaIndex(hit.mask)` ile ajanın altındaki alan her kare sorgulanır; alan `Camur` ise `agent.speed` yarıya (`3,5 → 1,75 m/sn`) indirilir:
- **Yavaşlama KAPALI** (`mudSlowdownEnabled = false`, Rota A `16,11 m`): `16,11 / 3,5 ≈ 4,60 sn`
- **Yavaşlama AÇIK** (`mudSlowdownEnabled = true`, Rota A: `10,11 m` normal + `6 m` çamur): `10,11 / 3,5 + 6,00 / 1,75 ≈ 6,32 sn` (`+1,72 sn` fark).
