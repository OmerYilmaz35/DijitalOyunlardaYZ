using UnityEngine;

/// <summary>
/// Üs uygulama sahnesi oyun döngüsü: yakalanma ve çıkış noktasına ulaşma kontrolü.
/// </summary>
public class GameLoop : MonoBehaviour
{
    public Transform player;
    public Transform exitZone;
    public Transform[] guards;
    public float catchDistance = 1.2f;
    public float exitRadius = 2f;

    public bool isGameOver;
    public string resultMessage = "Devam Ediyor";

    private void Update()
    {
        if (isGameOver || player == null) return;

        if (exitZone != null && Vector3.Distance(player.position, exitZone.position) <= exitRadius)
        {
            isGameOver = true;
            resultMessage = "KAZANDIN! Üsten kaçtın.";
            Debug.Log("[GameLoop] " + resultMessage);
            return;
        }

        if (guards != null)
        {
            foreach (var g in guards)
            {
                if (g != null && Vector3.Distance(player.position, g.position) <= catchDistance)
                {
                    isGameOver = true;
                    resultMessage = "YAKALANDIN! Bekçi seni yakaladı.";
                    Debug.Log("[GameLoop] " + resultMessage);
                    return;
                }
            }
        }
    }
}
