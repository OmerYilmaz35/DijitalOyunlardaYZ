// Dosya: Assets/Scripts/Guard/GuardStates.cs
using UnityEngine;

// Global durum: her karede, mevcut durumdan ÖNCE çalışır (6.2)
// Araştır'da oyuncuyu görürse ek kod yazmadan Kovala'ya geçirir.
public class GuardGlobal : State<Guard>
{
    public override void Execute(Guard g)
    {
        if (!g.CanSeePlayer()) return;

        g.lastSeenPosition = g.player.position;
        g.lastSeenTime = Time.time;
        if (!g.FSM.IsIn(g.Chase)) g.FSM.ChangeState(g.Chase);
    }
}

public class GuardPatrol : State<Guard>
{
    public override string Name => "Devriye";

    public override void Enter(Guard g)
    {
        g.SetColor(Color.green);
        g.Agent.SetDestination(g.patrolPoints[g.patrolIndex].position);
    }

    public override void Execute(Guard g)
    {
        if (g.DoorBlocksMe()) { g.FSM.ChangeState(g.WaitAtDoor); return; }

        if (g.Arrived()) // noktaya vardı: durum değişmez, sıradaki nokta (3.2)
        {
            g.patrolIndex = (g.patrolIndex + 1) % g.patrolPoints.Length;
            g.Agent.SetDestination(g.patrolPoints[g.patrolIndex].position);
        }
    }
}

public class GuardChase : State<Guard>
{
    public override string Name => "Kovala";

    public override void Enter(Guard g)
    {
        g.SetColor(Color.red);
        g.Agent.speed = g.chaseSpeed;
    }

    public override void Execute(Guard g)
    {
        if (Time.time - g.lastSeenTime > g.loseTime) { g.FSM.ChangeState(g.Search); return; }
        g.Agent.SetDestination(g.lastSeenPosition);
    }

    public override void Exit(Guard g)
    {
        g.Agent.speed = g.patrolSpeed; // Enter'da değişen ayarı geri al
    }
}

public class GuardSearch : State<Guard>
{
    float lookTimer; // bu bekçiye ait durum nesnesi olduğu için veri tutabilir (6.5)

    public override string Name => "Ara";

    public override void Enter(Guard g)
    {
        g.SetColor(Color.yellow);
        g.Agent.SetDestination(g.lastSeenPosition);
        lookTimer = g.searchTime; // her girişte süre sıfırdan başlar (3.3)
    }

    public override void Execute(Guard g)
    {
        if (g.DoorBlocksMe()) { g.FSM.ChangeState(g.WaitAtDoor); return; }
        if (!g.Arrived()) return; // henüz varmadı

        g.transform.Rotate(0f, 90f * Time.deltaTime, 0f); // dönerek bakın
        lookTimer -= Time.deltaTime;
        if (lookTimer <= 0f) g.FSM.ChangeState(g.Patrol);
    }
}

/// <summary>
/// Ödev (5. Durum): Araştır
/// - Renk: Camgöbeği (Color.cyan) — diğer dört renkten (yeşil, kırmızı, sarı, gri) farklı.
/// - Sesin geldiği noktaya gider, 3 sn dönerek bakınır ve Devriye'ye döner.
/// - Oyuncuyu görürse GuardGlobal otomatik olarak Kovala'ya geçirir.
/// </summary>
public class GuardInvestigate : State<Guard>
{
    float lookTimer;

    public override string Name => "Araştır";

    public override void Enter(Guard g)
    {
        g.SetColor(Color.cyan);
        g.Agent.speed = g.investigateSpeed;
        g.Agent.SetDestination(g.lastNoisePosition);
        lookTimer = g.investigateTime; // her girişte 3 sn sıfırdan başlar
    }

    public override void Execute(Guard g)
    {
        if (g.DoorBlocksMe()) { g.FSM.ChangeState(g.WaitAtDoor); return; }
        if (!g.Arrived()) return; // ses noktasına henüz varmadı

        g.transform.Rotate(0f, 90f * Time.deltaTime, 0f); // 3 sn dönerek bakın
        lookTimer -= Time.deltaTime;
        if (lookTimer <= 0f) g.FSM.ChangeState(g.Patrol);
    }

    public override void Exit(Guard g)
    {
        g.Agent.speed = g.patrolSpeed; // Enter'da değişen hızı geri al (5.2 kuralı)
    }
}

public class GuardWaitAtDoor : State<Guard>
{
    public override string Name => "KapıdaBekle";

    public override void Enter(Guard g)
    {
        g.SetColor(Color.gray);
        g.Agent.isStopped = true;
    }

    public override void Execute(Guard g)
    {
        if (g.door.IsOpen) g.FSM.RevertToPreviousState(); // Devriye, Ara ya da Araştır
    }

    public override void Exit(Guard g)
    {
        g.Agent.isStopped = false; // bu satır olmazsa bekçi donar (5.2)
    }
}
