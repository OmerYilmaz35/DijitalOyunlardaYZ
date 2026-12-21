// Dosya: Assets/Scripts/PlayerMove.cs
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// New Input System ile üstten görünümde basit oyuncu hareketi (WASD).
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerMove : MonoBehaviour
{
    public float speed = 5f;
    public float turnSpeed = 12f;
    public float gravity = -20f;

    CharacterController cc;
    InputAction move;
    float verticalSpeed;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        if (InputSystem.actions != null)
            move = InputSystem.actions.FindAction("Move");
    }

    void Update()
    {
        if (move == null) return;

        Vector2 input = move.ReadValue<Vector2>();
        Vector3 dir = new Vector3(input.x, 0f, input.y);
        if (dir.sqrMagnitude > 1f) dir.Normalize();

        if (dir.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 1f - Mathf.Exp(-turnSpeed * Time.deltaTime));

        if (cc.isGrounded && verticalSpeed < 0f) verticalSpeed = -2f;
        verticalSpeed += gravity * Time.deltaTime;

        cc.Move((dir * speed + Vector3.up * verticalSpeed) * Time.deltaTime);
    }
}
