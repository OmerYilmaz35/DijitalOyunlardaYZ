using UnityEngine;

/// <summary>
/// Craig Reynolds temel steering (yönlendirme) davranışları:
/// Seek, Flee, Arrive, Pursuit, Evade ve Wander.
/// </summary>
public static class SteeringBehaviors
{
    /// <summary>
    /// Hedefe en yüksek hızla yönelme (Seek).
    /// </summary>
    public static Vector3 Seek(Vehicle agent, Vector3 target)
    {
        Vector3 toTarget = target - agent.transform.position;
        toTarget.y = 0f;
        if (toTarget.sqrMagnitude < 0.0001f) return Vector3.zero;

        Vector3 desired = toTarget.normalized * agent.maxSpeed;
        return desired - agent.velocity;
    }

    /// <summary>
    /// Tehdit noktasından belirli bir panik mesafesi içinde kaçma (Flee).
    /// </summary>
    public static Vector3 Flee(Vehicle agent, Vector3 threat, float panicDistance = 10f)
    {
        Vector3 fromThreat = agent.transform.position - threat;
        fromThreat.y = 0f;

        if (panicDistance > 0f && fromThreat.sqrMagnitude > panicDistance * panicDistance)
            return Vector3.zero;

        if (fromThreat.sqrMagnitude < 0.0001f)
            fromThreat = agent.transform.forward;

        Vector3 desired = fromThreat.normalized * agent.maxSpeed;
        return desired - agent.velocity;
    }

    /// <summary>
    /// Hedefe yaklaştıkça yumuşakça yavaşlayarak durma (Arrive).
    /// </summary>
    public static Vector3 Arrive(Vehicle agent, Vector3 target, float slowRadius = 3f, float stopRadius = 0.25f)
    {
        Vector3 toTarget = target - agent.transform.position;
        toTarget.y = 0f;
        float dist = toTarget.magnitude;

        if (dist <= stopRadius)
            return -agent.velocity;

        float targetSpeed = dist < slowRadius
            ? agent.maxSpeed * (dist / Mathf.Max(0.01f, slowRadius))
            : agent.maxSpeed;

        Vector3 desired = (toTarget / dist) * targetSpeed;
        return desired - agent.velocity;
    }

    /// <summary>
    /// Hareketli hedefin gelecekteki konumunu öngörerek takip etme (Pursuit).
    /// </summary>
    public static Vector3 Pursuit(Vehicle agent, Vehicle target)
    {
        if (target == null) return Vector3.zero;

        Vector3 toTarget = target.transform.position - agent.transform.position;
        toTarget.y = 0f;

        float combinedSpeed = agent.maxSpeed + target.velocity.magnitude;
        float lookAhead = combinedSpeed > 0.01f ? toTarget.magnitude / combinedSpeed : 0f;
        Vector3 futurePos = target.transform.position + target.velocity * lookAhead;

        return Seek(agent, futurePos);
    }

    /// <summary>
    /// Hareketli takipçinin gelecekteki konumundan kaçma (Evade).
    /// </summary>
    public static Vector3 Evade(Vehicle agent, Vehicle pursuer, float panicDistance = 10f)
    {
        if (pursuer == null) return Vector3.zero;

        Vector3 toPursuer = pursuer.transform.position - agent.transform.position;
        toPursuer.y = 0f;

        float combinedSpeed = agent.maxSpeed + pursuer.velocity.magnitude;
        float lookAhead = combinedSpeed > 0.01f ? toPursuer.magnitude / combinedSpeed : 0f;
        Vector3 futurePos = pursuer.transform.position + pursuer.velocity * lookAhead;

        return Flee(agent, futurePos, panicDistance);
    }

    /// <summary>
    /// Öndeki hayali çember üzerinde yumuşak rastgele gezinme (Wander).
    /// </summary>
    public static Vector3 Wander(Vehicle agent, ref float wanderAngle, float circleDist = 2.5f, float circleRadius = 1.2f, float jitter = 2.5f)
    {
        wanderAngle += Random.Range(-jitter, jitter) * Time.deltaTime;

        Vector3 forward = agent.velocity.sqrMagnitude > 0.01f
            ? agent.velocity.normalized
            : agent.transform.forward;

        Vector3 circleCenter = agent.transform.position + forward * circleDist;
        Vector3 offset = new Vector3(Mathf.Cos(wanderAngle), 0f, Mathf.Sin(wanderAngle)) * circleRadius;
        Vector3 target = circleCenter + offset;

        return Seek(agent, target);
    }
}
