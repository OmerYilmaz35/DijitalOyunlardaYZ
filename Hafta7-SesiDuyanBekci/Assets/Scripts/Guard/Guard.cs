// Dosya: Assets/Scripts/Guard/Guard.cs
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Guard : MonoBehaviour
{
    [Header("Sahne")]
    public Transform player;
    public Transform[] patrolPoints;
    public SlidingDoor door;

    [Header("Hız (m/sn)")]
    public float patrolSpeed = 2f;
    public float investigateSpeed = 2.5f;
    public float chaseSpeed = 4f;

    [Header("Görüş (3. hafta)")]
    public float viewDistance = 10f;
    public float viewAngle = 120f;

    [Header("Süreler ve Mesafeler")]
    public float loseTime = 1f;           // bu kadar süre görmezse Ara'ya geçer
    public float searchTime = 5f;         // son görülen noktada bakınma süresi
    public float doorStopDistance = 2.5f; // kapalı kapıya bu kadar yaklaşınca bekler

    [Header("İşitme (Ödev: Sesi Duyan Bekçi)")]
    public float hearingDistance = 8f;    // sese 8 m'den yakınsa duyar (duvarlar sesi kesmez)
    public float investigateTime = 3f;    // ses noktasında bakınma süresi (3 sn)

    // Durum nesneleri: her bekçinin kendi kopyası (6.5)
    public readonly GuardPatrol Patrol = new();
    public readonly GuardChase Chase = new();
    public readonly GuardSearch Search = new();
    public readonly GuardWaitAtDoor WaitAtDoor = new();
    public readonly GuardInvestigate Investigate = new(); // 5. durum: Araştır

    public StateMachine<Guard> FSM { get; private set; }
    public NavMeshAgent Agent { get; private set; }

    [HideInInspector] public int patrolIndex;
    [HideInInspector] public Vector3 lastSeenPosition;
    [HideInInspector] public float lastSeenTime;
    [HideInInspector] public Vector3 lastNoisePosition;

    Renderer rend;

    void Awake()
    {
        Agent = GetComponent<NavMeshAgent>();
        Agent.speed = patrolSpeed;
        rend = GetComponent<Renderer>();

        FSM = new StateMachine<Guard>(this);
        FSM.Global = new GuardGlobal();
    }

    void Start()
    {
        if (player == null || patrolPoints == null || patrolPoints.Length == 0)
        {
            Debug.LogError("Guard: Player ve en az bir devriye noktası atanmalı.");
            enabled = false;
            return;
        }
        FSM.ChangeState(Patrol);
    }

    void Update()
    {
        FSM.Update();
    }

    /// <summary>
    /// Ödev: Oyuncu ses çıkardığında çağrılır.
    /// - 8 m'den yakınsa duyar (duvarlar sesi kesmez).
    /// - Yalnızca Devriye veya Ara durumundayken Araştır'a geçer.
    /// - Kovala durumundayken sesi görmezden gelir.
    /// </summary>
    public void HearNoise(Vector3 position)
    {
        float dist = Vector3.Distance(transform.position, position);
        if (dist > hearingDistance)
            return;

        // Kovala durumundayken sesi görmezden gelir
        if (FSM.IsIn(Chase))
            return;

        // Yalnızca Devriye veya Ara durumundayken Araştır'a geçer
        if (FSM.IsIn(Patrol) || FSM.IsIn(Search))
        {
            lastNoisePosition = position;
            FSM.ChangeState(Investigate);
        }
    }

    // Görüş: mesafe, açı, engel (3. hafta)
    public bool CanSeePlayer()
    {
        Vector3 eye = transform.position;
        Vector3 toPlayer = player.position + Vector3.up * 0.5f - eye;

        if (toPlayer.magnitude > viewDistance) return false;
        if (Vector3.Angle(transform.forward, toPlayer) > viewAngle / 2f) return false;

        return Physics.Raycast(eye, toPlayer.normalized, out RaycastHit hit, viewDistance)
            && hit.transform.IsChildOf(player);
    }

    // Kapı kapalı ve bekçi kapıya yakın mı? Yükseklik farkı sayılmaz.
    public bool DoorBlocksMe()
    {
        if (door == null || door.IsOpen) return false;
        Vector3 d = door.transform.position - transform.position;
        d.y = 0f;
        return d.magnitude < doorStopDistance;
    }

    // NavMeshAgent hedefe vardı mı?
    public bool Arrived()
    {
        return !Agent.pathPending && Agent.remainingDistance <= Agent.stoppingDistance + 0.1f;
    }

    public void SetColor(Color c)
    {
        if (rend != null) rend.material.color = c;
    }

    // Son görülen noktayı (sarı) ve son ses noktasını (camgöbeği) Scene penceresinde göster
    void OnDrawGizmos()
    {
        // İşitme menzili (ince camgöbeği çember)
        Gizmos.color = new Color(0f, 1f, 1f, 0.25f);
        Gizmos.DrawWireSphere(transform.position, hearingDistance);

        if (FSM == null) return;

        if (FSM.IsIn(Chase) || FSM.IsIn(Search))
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(lastSeenPosition, 0.4f);
        }
        else if (FSM.IsIn(Investigate))
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(lastNoisePosition, 0.4f);
        }
    }
}
