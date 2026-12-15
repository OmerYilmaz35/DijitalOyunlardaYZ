using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 3. Hafta: Kare hızından bağımsız yumuşatmalı üçüncü kişi takip kamerası.
/// </summary>
public class TakipKamerasi : MonoBehaviour
{
    [SerializeField] public Transform hedef;
    [SerializeField] float mesafe = 6f;
    [SerializeField] float odakYuksekligi = 0.6f; // kapsül pivotu ortada: baş hizası
    [SerializeField] float hassasiyet = 0.15f;    // derece / piksel
    [SerializeField] float minPitch = -20f, maksPitch = 60f;
    [SerializeField] float keskinlik = 10f;       // k (1/s)
    [SerializeField] LayerMask engeller = 1;      // Default katmanı (duvar/tepe çarpışması için)

    InputAction look;
    float yaw, pitch = 20f;

    void Awake()
    {
        if (InputSystem.actions != null)
            look = InputSystem.actions.FindAction("Player/Look");

        if (hedef != null)
            yaw = hedef.eulerAngles.y;

        Cursor.lockState = CursorLockMode.Locked; // editörde Esc ile serbest kalır
    }

    void LateUpdate()
    {
        if (hedef == null) return;

        if (look != null)
        {
            Vector2 fark = look.ReadValue<Vector2>(); // fare: dt ile çarpılmaz
            yaw += fark.x * hassasiyet;
            pitch = Mathf.Clamp(pitch - fark.y * hassasiyet, minPitch, maksPitch);
        }

        Quaternion donus = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 odak = hedef.position + Vector3.up * odakYuksekligi;
        Vector3 geri = -(donus * Vector3.forward);

        // Engel arkasına girme önlemi (Alıştırma 7)
        float m = mesafe;
        if (Physics.SphereCast(odak, 0.3f, geri, out RaycastHit hit, mesafe, engeller, QueryTriggerInteraction.Ignore))
            m = hit.distance;

        Vector3 istenen = odak + geri * m;
        float t = 1f - Mathf.Exp(-keskinlik * Time.deltaTime); // FPS'ten bağımsız
        transform.position = Vector3.Lerp(transform.position, istenen, t);
        transform.LookAt(odak);
    }
}
