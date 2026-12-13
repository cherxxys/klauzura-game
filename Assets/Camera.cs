using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Close Framing & Smoothing")]
    [SerializeField] private Vector2 offset = new Vector2(0f, 1.2f);
    [SerializeField] private float smoothTime = 0.08f; // Lower = tighter follow
    [SerializeField] private float closeOrthographicSize = 4.5f; // Smaller = closer zoom

    [Header("Optional Level Bounds")]
    [SerializeField] private bool useBounds = false;
    [SerializeField] private Vector2 minBounds;
    [SerializeField] private Vector2 maxBounds;

    private Camera cam;
    private Vector3 velocity = Vector3.zero;
    private float zPosition;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        zPosition = transform.position.z; // Keep camera Z (usually -10)
    }

    private void OnValidate()
    {
        if (cam == null)
        {
            cam = GetComponent<Camera>();
        }

        if (cam != null && cam.orthographic && closeOrthographicSize > 0f)
        {
            cam.orthographicSize = closeOrthographicSize;
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        float desiredX = target.position.x + offset.x;
        float desiredY = target.position.y + offset.y;

        if (useBounds)
        {
            desiredX = Mathf.Clamp(desiredX, minBounds.x, maxBounds.x);
            desiredY = Mathf.Clamp(desiredY, minBounds.y, maxBounds.y);
        }

        Vector3 desiredPosition = new Vector3(desiredX, desiredY, zPosition);
        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref velocity,
            smoothTime
        );
    }
}
