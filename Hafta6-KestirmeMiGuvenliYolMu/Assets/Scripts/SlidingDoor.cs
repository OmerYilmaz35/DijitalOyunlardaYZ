// Dosya: Assets/Scripts/SlidingDoor.cs
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

// K tuşu kapıyı açar/kapatır. Açıkken kapı zemine gömülür ve ağı oymaz.
[RequireComponent(typeof(NavMeshObstacle))]
public class SlidingDoor : MonoBehaviour
{
    public float closedY = 1f;     // kapalıyken merkez yüksekliği (2 m'lik kapı zeminde durur)
    public float openY = -1.1f;    // açıkken kapı tamamen zeminin altında
    public float speed = 2f;       // metre/saniye
    public bool startOpen = true;

    NavMeshObstacle obstacle;
    InputAction toggle;
    bool isOpen;
    public bool IsOpen => isOpen;  // salt okunur: 7. haftadaki bekçi okur, değiştiremez

    void Awake()
    {
        obstacle = GetComponent<NavMeshObstacle>();
        if (InputSystem.actions != null)
            toggle = InputSystem.actions.FindAction("ToggleDoor");
        isOpen = startOpen;
        SetY(isOpen ? openY : closedY);
        obstacle.enabled = !isOpen;
    }

    void Update()
    {
        // 1. Tuşa basıldı: durumu değiştir, engeli hemen aç/kapat
        bool pressed = (toggle != null && toggle.WasPressedThisFrame())
                    || (toggle == null && Keyboard.current != null && Keyboard.current.kKey.wasPressedThisFrame);

        if (pressed)
        {
            isOpen = !isOpen;
            obstacle.enabled = !isOpen;
        }

        // 2. Kapıyı hedef yükseğe doğru kaydır
        float targetY = isOpen ? openY : closedY;
        SetY(Mathf.MoveTowards(transform.position.y, targetY, speed * Time.deltaTime));
    }

    void SetY(float y)
    {
        Vector3 p = transform.position;
        p.y = y;
        transform.position = p;
    }
}
