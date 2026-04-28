using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;

    [Header("Distance")]
    [SerializeField] private float distance = 4f;
    [SerializeField] private float minDistance = 1.5f;
    [SerializeField] private float maxDistance = 10f;

    [Header("Height")]
    [SerializeField] private float heightOffset = 1.5f;

    [Header("Mouse Sensitivity")]
    [SerializeField] private float sensitivityX = 3f;
    [SerializeField] private float sensitivityY = 2f;

    [Header("Vertical Angle Clamp")]
    [SerializeField] private float minYAngle = -20f;
    [SerializeField] private float maxYAngle = 60f;

    [Header("Scroll Zoom")]
    [SerializeField] private bool enableZoom = true;
    [SerializeField] private float zoomSpeed = 2f;

    [Header("Smoothing")]
    [SerializeField] private float smoothTime = 0.08f;

    private float yaw = 0f;
    private float pitch = 20f;
    private Vector3 velocity = Vector3.zero;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (player != null)
        {
            yaw = player.eulerAngles.y;
            UpdateCameraPosition(true); // Snap instantly on start
        }
    }

    void LateUpdate()
    {
        if (player == null) return;

        HandleMouseInput();
        HandleZoom();
        UpdateCameraPosition(false); // Smooth movement
    }

    void HandleMouseInput()
    {
        yaw   += Input.GetAxis("Mouse X") * sensitivityX;
        pitch -= Input.GetAxis("Mouse Y") * sensitivityY;
        pitch  = Mathf.Clamp(pitch, minYAngle, maxYAngle);
    }

    void HandleZoom()
    {
        if (!enableZoom) return;

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        distance -= scroll * zoomSpeed * 10f * Time.deltaTime * 60f;
        distance  = Mathf.Clamp(distance, minDistance, maxDistance);
    }

    void UpdateCameraPosition(bool snapToPosition = false)
    {
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 direction   = rotation * Vector3.back; 
        Vector3 pivot       = player.position + Vector3.up * heightOffset;
        Vector3 desiredPosition = pivot + direction * distance;

        if (Physics.Linecast(pivot, desiredPosition, out RaycastHit hit))
            desiredPosition = hit.point + hit.normal * 0.2f;

        if (snapToPosition)
        {
            transform.position = desiredPosition;
            velocity = Vector3.zero;
        }
        else
        {
            transform.position = Vector3.SmoothDamp(
                transform.position, desiredPosition, ref velocity, smoothTime);
        }

        transform.LookAt(pivot);
    }
}