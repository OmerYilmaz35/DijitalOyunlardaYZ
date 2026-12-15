using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 3. Hafta: New Input System ve CharacterController ile oyuncu hareketi.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class CCHareket : MonoBehaviour
{
    [SerializeField] public Transform kamera;
    [SerializeField] float yurumeHizi = 4f, kosmaHizi = 7f;
    [SerializeField] float ziplamaYuksekligi = 1.5f, yercekimi = -9.81f;
    [SerializeField] float donusHizi = 720f; // derece/saniye

    CharacterController cc;
    InputAction move, jump, sprint;
    float dikeyHiz;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        if (kamera == null && Camera.main != null)
            kamera = Camera.main.transform;

        if (InputSystem.actions != null)
        {
            move = InputSystem.actions.FindAction("Player/Move");
            jump = InputSystem.actions.FindAction("Player/Jump");
            sprint = InputSystem.actions.FindAction("Player/Sprint");
        }
    }

    void Update()
    {
        if (move == null) return;

        float dt = Time.deltaTime;
        Vector3 yon = Hareket.IstenenYon(move.ReadValue<Vector2>(), kamera);
        float hiz = (sprint != null && sprint.IsPressed()) ? kosmaHizi : yurumeHizi;

        // Yerdeyken küçük bir aşağı hız: kapsül zemine basılı kalır, isGrounded titremez
        if (cc.isGrounded && dikeyHiz < 0f) dikeyHiz = -2f;
        if (cc.isGrounded && jump != null && jump.WasPressedThisFrame())
            dikeyHiz = Mathf.Sqrt(2f * -yercekimi * ziplamaYuksekligi);

        dikeyHiz += yercekimi * dt; // Euler: hız

        Vector3 hizVektoru = yon * hiz + Vector3.up * dikeyHiz;
        cc.Move(hizVektoru * dt);   // Euler: konum

        if (yon.sqrMagnitude > 0.001f)
        {
            Quaternion hedef = Quaternion.LookRotation(yon);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, hedef, donusHizi * dt);
        }
    }
}
