// Dosya: Assets/Scripts/AreaCostToggle.cs
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using Unity.AI.Navigation;

// Deney paneli: M çamur maliyetini değiştirir, J atlama bağlantısını açıp kapatır
[RequireComponent(typeof(NavMeshAgent))]
public class AreaCostToggle : MonoBehaviour
{
    public NavMeshLink jumpLink;
    public string mudAreaName = "Camur";
    public float[] mudCosts = { 1f, 2f, 5f, 10f };

    NavMeshAgent agent;
    InputAction cycleMud, toggleLink;
    int mudArea, costIndex;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (InputSystem.actions != null)
        {
            cycleMud = InputSystem.actions.FindAction("CycleMudCost");
            toggleLink = InputSystem.actions.FindAction("ToggleLink");
        }
        mudArea = NavMesh.GetAreaFromName(mudAreaName); // alanın sıra numarası (User 3 -> 3)
        if (mudArea < 0)
            Debug.LogError($"'{mudAreaName}' adlı alan yok: Navigation > Areas sekmesini kontrol edin.");
    }

    void Start() => ApplyMudCost();

    void Update()
    {
        // 1. M: sıradaki çamur maliyetine geç
        bool mudPressed = (cycleMud != null && cycleMud.WasPressedThisFrame())
                       || (cycleMud == null && Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame);
        if (mudPressed)
        {
            costIndex = (costIndex + 1) % mudCosts.Length;
            ApplyMudCost();
        }

        // 2. J: bağlantıyı aç/kapat
        bool linkPressed = (toggleLink != null && toggleLink.WasPressedThisFrame())
                        || (toggleLink == null && Keyboard.current != null && Keyboard.current.jKey.wasPressedThisFrame);
        if (linkPressed && jumpLink != null)
            jumpLink.activated = !jumpLink.activated;
    }

    void ApplyMudCost()
    {
        if (mudArea >= 0) agent.SetAreaCost(mudArea, mudCosts[costIndex]); // yalnızca bu ajan için
    }

    void OnGUI()
    {
        string link = (jumpLink != null && jumpLink.activated) ? "açık" : "kapalı";
        GUI.Label(new Rect(10, 60, 500, 25), $"[M] Çamur maliyeti: {mudCosts[costIndex]}    [J] Bağlantı: {link}    [K] Kapı");
    }
}
