using UnityEngine;

/// <summary>
/// Sürüye Kurt Girdi oyun döngüsü: süre, kurtarılan koyun hedefi ve yenilen koyun limiti.
/// </summary>
public class HerdGame : MonoBehaviour
{
    public Pen pen;
    public Wolf wolf;
    public int goal = 15;
    public float timeLeft = 90f;

    public bool isGameOver;
    public string status = "Oynanıyor";

    private void Update()
    {
        if (isGameOver) return;

        timeLeft -= Time.deltaTime;

        // TODO 1: Yeterli koyun ağıla ulaştıysa kazan
        if (pen != null && pen.saved >= goal)
        {
            isGameOver = true;
            status = $"KAZANDIN! {pen.saved}/{goal} koyun kurtarıldı.";
            Debug.Log("[HerdGame] " + status);
            return;
        }

        // TODO 2: Süre bittiyse veya kurt 10'dan fazla koyun yediyse kaybet
        if (timeLeft <= 0f || (wolf != null && wolf.eaten > 10))
        {
            isGameOver = true;
            status = $"KAYBETTİN! Kurtarılan: {pen?.saved ?? 0}, Yenilen: {wolf?.eaten ?? 0}";
            Debug.Log("[HerdGame] " + status);
        }
    }
}
