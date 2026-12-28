using UnityEngine;

/// <summary>
/// Kurt (Wolf) 3 durumlu FSM: Wander, Hunt (Pursuit) ve Flee (Oyuncudan kaçış öncelikli).
/// </summary>
[RequireComponent(typeof(Vehicle))]
public class Wolf : MonoBehaviour
{
    public enum State { Wander, Hunt, Flee }

    public FlockManager flock;
    public Transform player;

    [Header("Mesafe Eşikleri")]
    public float huntDistance = 12f;
    public float eatDistance = 1.1f;
    public float fearDistance = 6f;
    public float safeDistance = 10f;

    [Header("Durum")]
    public State currentState = State.Wander;
    public int eaten;

    private Vehicle vehicle;
    private Vehicle targetSheep;
    private float wanderAngle;

    private void Awake()
    {
        vehicle = GetComponent<Vehicle>();
    }

    private void Update()
    {
        float playerDistance = player != null
            ? Vector3.Distance(transform.position, player.position)
            : float.MaxValue;

        // TODO 1: Oyuncu korku mesafesindeyse her durumdan öncelikli olarak Flee'ye geç
        if (playerDistance < fearDistance)
        {
            currentState = State.Flee;
        }
        else if (currentState == State.Flee && playerDistance >= safeDistance)
        {
            // TODO 2: Güvenli mesafeye çıkınca Wander'a dön
            currentState = State.Wander;
        }

        switch (currentState)
        {
            case State.Flee:
                // TODO 3: Oyuncudan Flee ile kaç
                if (player != null)
                    vehicle.Accumulate(SteeringBehaviors.Flee(vehicle, player.position, safeDistance));
                break;

            case State.Hunt:
                DoHunt();
                break;

            case State.Wander:
                DoWander();
                break;
        }
    }

    private void DoWander()
    {
        vehicle.Accumulate(SteeringBehaviors.Wander(vehicle, ref wanderAngle));

        // TODO 4: Av menzilinde en yakın koyunu bulursa Hunt durumuna geç
        targetSheep = FindClosestSheep(huntDistance);
        if (targetSheep != null)
            currentState = State.Hunt;
    }

    private void DoHunt()
    {
        if (targetSheep == null || !targetSheep.gameObject.activeInHierarchy)
        {
            targetSheep = FindClosestSheep(huntDistance);
            if (targetSheep == null)
            {
                currentState = State.Wander;
                return;
            }
        }

        float dist = Vector3.Distance(transform.position, targetSheep.transform.position);
        if (dist > huntDistance * 1.4f)
        {
            targetSheep = null;
            currentState = State.Wander;
            return;
        }

        if (dist <= eatDistance)
        {
            eaten++;
            targetSheep.gameObject.SetActive(false);
            flock.UnregisterSheep(targetSheep);
            targetSheep = null;
            currentState = State.Wander;
            return;
        }

        // TODO 5: Hedef koyunu Pursuit ile kovala
        vehicle.Accumulate(SteeringBehaviors.Pursuit(vehicle, targetSheep));
    }

    private Vehicle FindClosestSheep(float maxRange)
    {
        if (flock == null) return null;
        Vehicle best = null;
        float bestDist = maxRange;
        foreach (var s in flock.Sheep)
        {
            if (s == null || !s.gameObject.activeInHierarchy) continue;
            float d = Vector3.Distance(transform.position, s.transform.position);
            if (d < bestDist)
            {
                bestDist = d;
                best = s;
            }
        }
        return best;
    }
}
