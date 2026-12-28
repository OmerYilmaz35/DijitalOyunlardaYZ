using UnityEngine;

/// <summary>
/// Oyuncu (WASD / Ok tuşları) hareket kontrolü.
/// </summary>
public class PlayerMove : MonoBehaviour
{
    public float speed = 7f;
    public Vehicle vehicle;

    private void Awake()
    {
        if (vehicle == null) vehicle = GetComponent<Vehicle>();
    }

    private void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 dir = new Vector3(h, 0f, v).normalized;

        Vector3 move = dir * speed;
        transform.position += move * Time.deltaTime;

        if (vehicle != null)
            vehicle.velocity = move;

        if (dir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
    }
}
