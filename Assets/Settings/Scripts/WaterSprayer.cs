
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class WaterSprayer : MonoBehaviour
{
    [Header("Water Settings")]
    public Transform hosePoint;
    public float waterRange = 5f;

    [Header("Water Appearance")]
    public float waterWidth = 0.03f;

    public Color waterStartColor = new Color(0.2f, 0.75f, 1f, 1f);
    public Color waterEndColor = new Color(0.2f, 0.75f, 1f, 0.9f);

    private LineRenderer waterLine;
    private Rigidbody2D playerBody;

    private Vector2 aimDirection = Vector2.right;
    private bool isSpraying = false;

    void Awake()
    {
        waterLine = GetComponent<LineRenderer>();
        playerBody = GetComponent<Rigidbody2D>();

        // Basic LineRenderer setup.
        waterLine.useWorldSpace = true;
        waterLine.positionCount = 2;

        // Control the overall thickness.
        waterLine.widthMultiplier = waterWidth;

        // Thin at the hose, slightly wider in the middle,
        // then taper towards the end.
        waterLine.widthCurve = new AnimationCurve(
            new Keyframe(0f, 0.3f),
            new Keyframe(0.12f, 0.85f),
            new Keyframe(0.75f, 0.55f),
            new Keyframe(1f, 0.05f)
        );

        waterLine.startColor = waterStartColor;
        waterLine.endColor = waterEndColor;

        waterLine.numCapVertices = 4;
        waterLine.numCornerVertices = 2;
        waterLine.alignment = LineAlignment.View;

        waterLine.enabled = false;
    }

    void LateUpdate()
    {
        // Hide the water when not spraying.
        if (!isSpraying || hosePoint == null)
        {
            waterLine.enabled = false;
            return;
        }

        waterLine.enabled = true;

        // Exact starting position: the hose nozzle.
        Vector3 startPosition = hosePoint.position;

        // Find objects in the water's path.
        RaycastHit2D[] hits = Physics2D.RaycastAll(
            startPosition,
            aimDirection,
            waterRange
        );

        Vector2 endPosition =
            (Vector2)startPosition + aimDirection * waterRange;

        float closestDistance = waterRange;

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == null)
                continue;

            // Ignore the player's own colliders.
            if (hit.collider.transform == transform ||
                hit.collider.transform.IsChildOf(transform) ||
                (playerBody != null &&
                 hit.collider.attachedRigidbody == playerBody))
            {
                continue;
            }

            // Keep the nearest valid collision.
            if (hit.distance < closestDistance)
            {
                closestDistance = hit.distance;
                endPosition = hit.point;
            }
        }

        // Draw the stream from the hose to its endpoint.
        waterLine.SetPosition(0, startPosition);

        waterLine.SetPosition(
            1,
            new Vector3(
                endPosition.x,
                endPosition.y,
                startPosition.z
            )
        );
    }

    public void SetAimDirection(Vector2 direction)
    {
        if (direction.sqrMagnitude > 0.001f)
        {
            aimDirection = direction.normalized;
        }
    }

    public void SetSpraying(bool spraying)
    {
        isSpraying = spraying;
    }

    void OnDisable()
    {
        if (waterLine != null)
        {
            waterLine.enabled = false;
        }
    }
}
