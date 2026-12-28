using UnityEngine;

/// <summary>
/// Craig Reynolds otonom ajan (Vehicle) hareket modeli.
/// Steering kuvvetlerini biriktirir, ivmeye ve hıza dönüştürür.
/// </summary>
public class Vehicle : MonoBehaviour
{
    [Header("Hareket Parametreleri")]
    public float maxSpeed = 6f;
    public float maxForce = 12f;
    public float mass = 1f;
    public float turnSpeed = 10f;

    [Header("Çalışma Zamanı Durumu")]
    public Vector3 velocity;
    private Vector3 steeringForce;

    /// <summary>
    /// Bu karede uygulanacak steering kuvvetini biriktirir.
    /// </summary>
    public void Accumulate(Vector3 force)
    {
        steeringForce += force;
    }

    /// <summary>
    /// Biriken kuvveti doğrudan sıfırlar.
    /// </summary>
    public void ClearForce()
    {
        steeringForce = Vector3.zero;
    }

    private void Update()
    {
        // Yalnızca yatay (XZ) düzlemde hareket
        steeringForce.y = 0f;

        Vector3 clampedForce = Vector3.ClampMagnitude(steeringForce, maxForce);
        Vector3 acceleration = clampedForce / Mathf.Max(0.01f, mass);

        velocity += acceleration * Time.deltaTime;
        velocity.y = 0f;
        velocity = Vector3.ClampMagnitude(velocity, maxSpeed);

        transform.position += velocity * Time.deltaTime;

        if (velocity.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(velocity.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
        }

        // Her kare sonunda kuvvet birikimini sıfırla
        steeringForce = Vector3.zero;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(transform.position, transform.position + velocity);
    }
}
