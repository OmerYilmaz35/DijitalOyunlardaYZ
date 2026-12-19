// Dosya: Assets/Scripts/NpcNavChase.cs
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent), typeof(LineRenderer))]
public class NpcNavChase : MonoBehaviour
{
    public Transform target;              // kovalanacak karakter
    public float repathInterval = 0.25f;  // hedefi kaç saniyede bir güncelle

    [Header("Ek Görev (+10): Çamurda Yavaşlama")]
    public bool mudSlowdownEnabled = true;
    public string mudAreaName = "Camur";
    public float normalSpeed = 3.5f;
    public float mudSpeedMultiplier = 0.5f;

    NavMeshAgent agent;
    LineRenderer line;
    float timer;
    NavMeshPathStatus lastStatus = NavMeshPathStatus.PathComplete;
    int mudArea = -1;
    float startTime;
    bool arrivedLogged;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        line = GetComponent<LineRenderer>();
        mudArea = NavMesh.GetAreaFromName(mudAreaName);
        agent.speed = normalSpeed;
    }

    void Start()
    {
        startTime = Time.time;
    }

    void Update()
    {
        if (target == null) return;

        // Ek görev (+10): Ajanın altındaki alanı sorgula; Camur ise hızı yarıya indir
        UpdateSurfaceSpeed();

        // 1. Hedef hareket ediyor: varış noktasını düzenli aralıklarla yenile
        timer -= Time.deltaTime;
        if (timer <= 0f && !agent.isOnOffMeshLink) // atlarken yeni yol isteme
        {
            agent.SetDestination(target.position);
            timer = repathInterval;
        }

        // 2. Yolun durumu değişince konsola yaz
        if (!agent.pathPending && agent.pathStatus != lastStatus)
        {
            lastStatus = agent.pathStatus;
            Debug.Log($"Yol durumu: {lastStatus}");
        }

        // Ek görev süre ölçümü: hedefe ulaşınca geçen süreyi konsola yaz
        if (!arrivedLogged && !agent.pathPending && agent.hasPath && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            arrivedLogged = true;
            Debug.Log($"[Süre Ölçümü] Hedefe ulaşıldı! Yavaşlama={(mudSlowdownEnabled ? "AÇIK" : "KAPALI")} | Süre: {Time.time - startTime:F2} sn");
        }

        // 3. Yolu göster: NavMesh'in bulduğu köşe noktaları
        Vector3[] corners = agent.path.corners;
        line.positionCount = corners.Length;
        for (int i = 0; i < corners.Length; i++)
            line.SetPosition(i, corners[i] + Vector3.up * 0.2f);
    }

    void UpdateSurfaceSpeed()
    {
        if (!mudSlowdownEnabled || mudArea < 0 || agent.isOnOffMeshLink)
        {
            agent.speed = normalSpeed;
            return;
        }

        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 1.0f, NavMesh.AllAreas))
        {
            int currentArea = AreaIndex(hit.mask);
            agent.speed = (currentArea == mudArea) ? normalSpeed * mudSpeedMultiplier : normalSpeed;
        }
    }

    static int AreaIndex(int mask)
    {
        for (int i = 0; i < 32; i++)
            if ((mask & (1 << i)) != 0) return i;
        return 0;
    }

    void OnDisable()
    {
        if (line != null) line.positionCount = 0;
    }
}
