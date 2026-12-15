using UnityEngine;

/// <summary>
/// 3. Hafta: Kameraya göre yatay düzlemde istenen hareket yönünü hesaplar.
/// </summary>
public static class Hareket
{
    public static Vector3 IstenenYon(Vector2 girdi, Transform kamera)
    {
        Vector3 ileri = kamera != null ? kamera.forward : Vector3.forward;
        ileri.y = 0f;
        if (ileri.sqrMagnitude > 1e-6f) ileri.Normalize();

        Vector3 sag = kamera != null ? kamera.right : Vector3.right;
        sag.y = 0f;
        if (sag.sqrMagnitude > 1e-6f) sag.Normalize();

        Vector3 yon = ileri * girdi.y + sag * girdi.x;
        return Vector3.ClampMagnitude(yon, 1f); // çapraz hızlanmayı önler
    }
}
