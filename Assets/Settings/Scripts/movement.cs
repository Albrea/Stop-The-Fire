
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 3f;

    [Header("Water Spraying")]
    public WaterSprayer waterSprayer;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private float horizontalInput;
    private float aimInput;

    private int facingDirection = 1;

    private Vector3 hoseRightPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        rb.freezeRotation = true;

        // Remember the original HosePoint position.
        if (waterSprayer != null && waterSprayer.hosePoint != null)
        {
            hoseRightPosition = waterSprayer.hosePoint.localPosition;
        }
    }

    void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        aimInput = Input.GetAxisRaw("Vertical");

        if (horizontalInput < 0)
        {
            facingDirection = -1;
        }
        else if (horizontalInput > 0)
        {
            facingDirection = 1;
        }

        spriteRenderer.flipX = facingDirection == -1;

        if (waterSprayer != null)
        {
            // Mirror the HosePoint's horizontal position.
            Vector3 hosePosition = hoseRightPosition;
            hosePosition.x *= facingDirection;

            waterSprayer.hosePoint.localPosition = hosePosition;

            // Calculate aiming direction.
            Vector2 aimDirection = new Vector2(
                facingDirection,
                aimInput
            ).normalized;

            waterSprayer.SetAimDirection(aimDirection);

            waterSprayer.SetSpraying(
                Input.GetKey(KeyCode.Space)
            );
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            horizontalInput * moveSpeed,
            rb.linearVelocity.y
        );
    }
}
