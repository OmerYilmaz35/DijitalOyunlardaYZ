// Dosya: Assets/Scripts/PlayerNoise.cs
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Ödev (Ses Betiği): New Input System'deki "MakeNoise" (N tuşu) eylemine basılınca
/// oyuncunun bulunduğu yerde ses çıkarır ve bekçiye bildirir.
/// Eski Input Manager kullanılmaz.
/// </summary>
public class PlayerNoise : MonoBehaviour
{
    public Guard guard;
    InputAction makeNoiseAction;

    void Awake()
    {
        if (InputSystem.actions != null)
            makeNoiseAction = InputSystem.actions.FindAction("MakeNoise");

        if (makeNoiseAction == null)
        {
            // InputSystem_Actions'a henüz eklenmemişse kodla New Input System eylemi bağla
            makeNoiseAction = new InputAction("MakeNoise", InputActionType.Button, "<Keyboard>/n");
        }
    }

    void OnEnable() => makeNoiseAction?.Enable();
    void OnDisable() => makeNoiseAction?.Disable();

    void Update()
    {
        if (makeNoiseAction != null && makeNoiseAction.WasPressedThisFrame())
        {
            Debug.Log($"[{Time.time:0.0} sn] Oyuncu ses çıkardı: {transform.position}");

            if (guard != null)
            {
                guard.HearNoise(transform.position);
            }
            else
            {
                foreach (Guard g in FindObjectsByType<Guard>(FindObjectsSortMode.None))
                    g.HearNoise(transform.position);
            }
        }
    }
}
