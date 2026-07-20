using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class PlayerJump : MonoBehaviour
{
    public float jumpPower = 500f;
    Rigidbody2D rb2d;
    Collider2D playerCollider;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
        {
            return;
        }

        if (keyboard.spaceKey.wasPressedThisFrame && IsGrounded())
        {
            rb2d.AddForce(transform.up * jumpPower);
        }
    }

    bool IsGrounded()
    {
        Bounds bounds = playerCollider.bounds;
        Vector2 checkPosition = new Vector2(bounds.center.x, bounds.min.y - 0.05f);
        Vector2 checkSize = new Vector2(bounds.size.x * 0.8f, 0.1f);

        Collider2D[] hits = Physics2D.OverlapBoxAll(checkPosition, checkSize, 0f);

        foreach (Collider2D hit in hits)
        {
            if (hit != playerCollider && !hit.isTrigger)
            {
                return true;
            }
        }

        return false;
    }
}
