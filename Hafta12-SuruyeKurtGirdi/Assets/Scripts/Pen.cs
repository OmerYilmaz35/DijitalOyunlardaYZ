using UnityEngine;

/// <summary>
/// Ağıl (Pen): İçine giren koyunları kurtarılmış sayar ve sürüyü günceller.
/// </summary>
public class Pen : MonoBehaviour
{
    public FlockManager flock;
    public float radius = 4f;
    public int saved;

    private void Update()
    {
        if (flock == null) return;

        for (int i = flock.Sheep.Count - 1; i >= 0; i--)
        {
            Vehicle sheep = flock.Sheep[i];
            if (sheep == null || !sheep.gameObject.activeInHierarchy) continue;

            // TODO 1: Koyunun ağıl merkezine uzaklığı radius içinde mi?
            if (Vector3.Distance(transform.position, sheep.transform.position) <= radius)
            {
                // TODO 2: Kurtarılan koyun sayısını artır ve koyunu devre dışı bırak
                saved++;
                sheep.gameObject.SetActive(false);
                flock.UnregisterSheep(sheep);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
