# Hafta 2 Ödevi — Akıllı Kule

**Ders:** Dijital Oyunlarda Yapay Zekâ  
**Konu:** Oyun YZ'sinin Fiziği (Euler entegrasyonu, kestirim ve balistik)

## İçerik
- `Vectors.cs`: Genişletilmiş `Vector2D` (`Truncate`, `Distance`, `DistanceSq`) ve 3B ek görev için `Vector3D`.
- `AgentAndKinematics.cs`: Yarı örtük Euler kullanan `Agent` sınıfı ile sabit ivmeli `FuturePosition` ve `TimeToCoverDistance` fonksiyonları.
- `SmartTurret.cs`:
  - `NisanAl(...)`: İkinci derece denklem `(V·V - s²)t² + 2(P·V)t + P·P = 0` ile kesin kestirim.
  - `NisanAlYaklasik(...)`: Buckland Pursuit yaklaşık kestirimi `t ≈ |P| / (s + |V|)`.
  - `AtisAcisi(...)`: 2B balistik alçak ve yüksek atış açıları (derece).
  - `FirlatmaHizi3D(...)` (**Ek Görev — 3B**): `Vector3D` fırlatma hızı vektörü, yaw/pitch açıları ve uçuş süresi.
- `Program.cs`: Laboratuvar doğrulamaları, 6 kestirim senaryosu (yaklaşık vs kesin yan yana), balistik testleri ve 3B ek görev çıktısı.

## Yorum: Yaklaşık Yöntem Nerede Yetersiz Kalır?
Yaklaşık kestirim formülü (`t ≈ |P| / (s + |V|)`) hedefin hareket yönünü dikkate almaz, yalnızca süratini paydaya ekler; bu nedenle hedef kuleye **yaklaşırken** değil de **uzaklaşırken** veya **yandan geçerken** karşılaşma süresini olduğundan kısa hesaplar ve mermi hedefin gerisinde kalarak ıskalar. Özellikle tek atışlık ve yüksek hızlı/uzak hedeflerde (örneğin 10 m öteden 5 m/s hızla uzaklaşan hedefte) hata metreler boyutuna ulaşır. Ayrıca hedef mermiden daha hızlı kaçıyorsa bile yaklaşık formül pozitif bir `t` üreterek boşa ateş edilmesine yol açar; oysa kesin yöntem diskriminant ve kök kontrolü sayesinde yetişemeyeceğini anlayıp `false` döndürür. Bu yüzden yaklaşık yöntem her karede yönünü güncelleyen takipçi (Pursuit) ajanlar için yeterli olsa da, tek atışlık akıllı kulelerde kesin kestirim zorunludur.

## Çalıştırma
```bash
dotnet run
```
