using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SpaceObjectMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
        rb.linearDamping = 0f;

        // 初期方向をランダムに設定
        rb.linearVelocity =
            Random.onUnitSphere * moveSpeed;
    }

    private void FixedUpdate()
    {
        // 速度の大きさを一定に維持
        if (rb.linearVelocity.sqrMagnitude > 0.001f)
        {
            rb.linearVelocity =
                rb.linearVelocity.normalized * moveSpeed;
        }
    }
}