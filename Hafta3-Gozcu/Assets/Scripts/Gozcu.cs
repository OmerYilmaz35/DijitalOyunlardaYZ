using UnityEngine;

/// <summary>
/// 3. Hafta Ödevi: Gözcü Ajanı
/// - Kendi nokta çarpım hesabıyla görüş konisi (GorusKonisinde)
/// - Linecast ile görüş hattı (GorusHattiAcik)
/// - Çapraz çarpım ile sağ/sol bildirimi ve renk geri bildirimi
/// - Gizmos ile menzil küresi ve koni kenarları
/// - Ek Görevler (+10):
///   1) Tarama (+4): Başlangıç yönünden ±60° arasında 30°/s hızla tarama
///   2) Yükseklik tuzağı (+3): Yatay (90°) ve dikey (±30°) açı ayrı sınırlı
///   3) Takip (+3): Oyuncuyu görünce ona döner; 2 sn göremezse taramaya döner
/// </summary>
public class Gozcu : MonoBehaviour
{
    [Header("Temel Ayarlar")]
    [SerializeField] public Transform oyuncu;
    [SerializeField] float menzil = 15f;
    [SerializeField] float gorusAcisi = 90f;       // yatay koninin tamamı (derece)
    [SerializeField] float gozYuksekligi = 0.6f;   // pivottan yukarı
    [SerializeField] public LayerMask engeller = 1; // Default: arazi ve ağaçlar (Player seçili OLMAMALI)

    [Header("Ek Görevler (+10 Puan)")]
    [SerializeField] bool taramaAktif = true;
    [SerializeField] float taramaAcisi = 60f;      // başlangıç yönünden ±60°
    [SerializeField] float taramaHizi = 30f;       // derece/saniye

    [SerializeField] bool yukseklikSiniriAktif = true;
    [SerializeField] float dikeyYariAci = 30f;     // dikey ±30° sınırı

    [SerializeField] bool takipAktif = true;
    [SerializeField] float takipDonusHizi = 120f;  // oyuncuya dönerken açısal hız
    [SerializeField] float kayipSuresi = 2f;       // göremezse taramaya dönüş süresi

    Renderer govde;
    Quaternion baslangicYonu;
    float taramaYonu = 1f; // +1 sağa, -1 sola
    float sonGormeZamani = -999f;
    float logSayaci;

    void Awake()
    {
        govde = GetComponent<Renderer>();
        baslangicYonu = transform.rotation;
    }

    void Update()
    {
        if (oyuncu == null) return;

        Vector3 goz = transform.position + Vector3.up * gozYuksekligi;
        Vector3 hedefNokta = oyuncu.position + Vector3.up * 0.5f;

        bool goruyor = GorusKonisinde(goz, hedefNokta) && GorusHattiAcik(goz, hedefNokta);

        if (govde != null)
            govde.material.color = goruyor ? Color.red : Color.green;

        if (goruyor)
        {
            sonGormeZamani = Time.time;

            // Çapraz çarpım ile sağ/sol bilgisi (Unity sol el: Cross(ileri, hedef).y > 0 -> sağda)
            Vector3 yatayHedef = hedefNokta - goz;
            yatayHedef.y = 0f;
            float caprazY = Vector3.Cross(transform.forward, yatayHedef.normalized).y;
            string taraf = caprazY > 0.01f ? "SAĞDA" : (caprazY < -0.01f ? "SOLDA" : "TAM ÖNDE");

            logSayaci -= Time.deltaTime;
            if (logSayaci <= 0f)
            {
                Debug.Log($"[Gözcü] Oyuncu GÖRÜLDÜ! Konum: {taraf} (Cross.y = {caprazY:F2})");
                logSayaci = 0.5f;
            }

            // Ek görev: Takip (+3) — oyuncuya doğru dön
            if (takipAktif && yatayHedef.sqrMagnitude > 0.001f)
            {
                Quaternion hedefRot = Quaternion.LookRotation(yatayHedef.normalized, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, hedefRot, takipDonusHizi * Time.deltaTime);
            }
        }
        else
        {
            // Ek görev: Takip sonrası 2 sn bekleme, ardından Tarama (+4)
            bool takipBeklemede = takipAktif && (Time.time - sonGormeZamani < kayipSuresi);
            if (taramaAktif && !takipBeklemede)
            {
                Quaternion hedefTarama = baslangicYonu * Quaternion.Euler(0f, taramaYonu * taramaAcisi, 0f);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, hedefTarama, taramaHizi * Time.deltaTime);
                if (Quaternion.Angle(transform.rotation, hedefTarama) < 0.5f)
                    taramaYonu = -taramaYonu;
            }
        }
    }

    /// <summary>
    /// 1. hafta mantığıyla kendi nokta çarpım hesabımız:
    /// kare mesafe kontrolü + yatay/dikey açı kontrolü (Vector3.Angle kullanılmaz).
    /// </summary>
    bool GorusKonisinde(Vector3 goz, Vector3 hedef)
    {
        Vector3 fark = hedef - goz;
        float mesafeKare = fark.sqrMagnitude;
        if (mesafeKare > menzil * menzil) return false;
        if (mesafeKare < 1e-6f) return true;

        if (yukseklikSiniriAktif)
        {
            // Ek görev: Yükseklik tuzağı (+3) — yatay ve dikey açıyı ayrı sınırla
            Vector3 yatayFark = new Vector3(fark.x, 0f, fark.z);
            float yatayUzunluk = yatayFark.magnitude;
            if (yatayUzunluk < 1e-5f) return false;

            Vector3 ileriYatay = new Vector3(transform.forward.x, 0f, transform.forward.z).normalized;
            float yatayDot = Vector3.Dot(ileriYatay, yatayFark / yatayUzunluk);
            float yatayEsik = Mathf.Cos((gorusAcisi * 0.5f) * Mathf.Deg2Rad);
            if (yatayDot < yatayEsik) return false;

            // Dikey açı: sin(dikeyAci) = |fark.y| / |fark| <= sin(dikeyYariAci)
            float sinDikey = Mathf.Abs(fark.y) / Mathf.Sqrt(mesafeKare);
            if (sinDikey > Mathf.Sin(dikeyYariAci * Mathf.Deg2Rad)) return false;

            return true;
        }
        else
        {
            // Standart 3B koni (kendi nokta çarpım hesabımız)
            Vector3 yon = fark / Mathf.Sqrt(mesafeKare);
            float dot = Vector3.Dot(transform.forward, yon);
            float esik = Mathf.Cos((gorusAcisi * 0.5f) * Mathf.Deg2Rad);
            return dot >= esik;
        }
    }

    /// <summary>
    /// Gözden hedefe ışın: engeller maskesindeki bir şeye (tepe, ağaç) çarparsa false.
    /// </summary>
    bool GorusHattiAcik(Vector3 goz, Vector3 hedef)
    {
        return !Physics.Linecast(goz, hedef, engeller, QueryTriggerInteraction.Ignore);
    }

    void OnDrawGizmos()
    {
        Vector3 goz = transform.position + Vector3.up * gozYuksekligi;

        // Menzil küresi (tel küre)
        Gizmos.color = new Color(1f, 1f, 0f, 0.35f);
        Gizmos.DrawWireSphere(goz, menzil);

        // Görüş konisinin sol ve sağ kenarları
        float yariAci = gorusAcisi * 0.5f;
        Vector3 solKenar = Quaternion.AngleAxis(-yariAci, Vector3.up) * transform.forward;
        Vector3 sagKenar = Quaternion.AngleAxis(yariAci, Vector3.up) * transform.forward;

        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(goz, solKenar * menzil);
        Gizmos.DrawRay(goz, sagKenar * menzil);

        // Yay çizimi (görsel netlik için)
        int adim = 16;
        Vector3 onceki = goz + solKenar * menzil;
        for (int i = 1; i <= adim; i++)
        {
            float aci = Mathf.Lerp(-yariAci, yariAci, i / (float)adim);
            Vector3 sonraki = goz + (Quaternion.AngleAxis(aci, Vector3.up) * transform.forward) * menzil;
            Gizmos.DrawLine(onceki, sonraki);
            onceki = sonraki;
        }
    }
}
