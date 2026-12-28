using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Sürü yöneticisi (Hafta 11 + Hafta 12 eklentileri).
/// Koyun listesini ve kurt referansını dışarıya açar.
/// </summary>
public class FlockManager : MonoBehaviour
{
    public GameObject sheepPrefab;
    public int sheepCount = 25;
    public float spawnRadius = 8f;

    [Header("Referanslar")]
    public Transform player;
    public Transform wolf;

    [Header("Sürü Ağırlıkları")]
    public float neighborRadius = 3.5f;
    public float separationRadius = 1.5f;
    public float separationWeight = 1.8f;
    public float alignmentWeight = 1.0f;
    public float cohesionWeight = 1.0f;
    public float playerFleeWeight = 2.0f;
    public float wolfFleeWeight = 3.2f;

    private readonly List<Vehicle> sheep = new List<Vehicle>();
    public List<Vehicle> Sheep => sheep;

    private void Start()
    {
        if (sheepPrefab == null) return;
        for (int i = 0; i < sheepCount; i++)
        {
            Vector2 rnd = Random.insideUnitCircle * spawnRadius;
            Vector3 pos = transform.position + new Vector3(rnd.x, 0f, rnd.y);
            GameObject go = Instantiate(sheepPrefab, pos, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
            var v = go.GetComponent<Vehicle>();
            var agent = go.GetComponent<FlockAgent>();
            if (agent != null) agent.manager = this;
            if (v != null) sheep.Add(v);
        }
    }

    public void RegisterSheep(Vehicle v)
    {
        if (v != null && !sheep.Contains(v)) sheep.Add(v);
    }

    public void UnregisterSheep(Vehicle v)
    {
        if (v != null) sheep.Remove(v);
    }
}
