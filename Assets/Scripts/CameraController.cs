using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.U2D;

[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    [Header("Movement")]
    [Tooltip("Базовая скорость движения камеры при zoomLevel = 1")]
    public float baseMoveSpeed = 5f;
    [Tooltip("Скорость панорамирования при зажатом колесике мыши")]
    public float dragSpeed = 2f;
    [Tooltip("Коэффициент сглаживания движения")]
    [Range(0.01f, 1f)] public float moveSmooth = 0.05f;

    [SerializeField] int zoomLevel = 1;

    [Header("Bounds")]
    [Tooltip("Минимальные координаты, за которые камера не может выйти")]
    public Vector2 minBounds = new Vector2(-200f, -100f);
    [Tooltip("Максимальные координаты, за которые камера не может выйти")]
    public Vector2 maxBounds = new Vector2(200f, 100f);

    private Camera cam;
    [SerializeField] UnityEngine.Rendering.Universal.PixelPerfectCamera pixelPerfectCamera;
    private Vector3 targetPosition;
    private Vector3 velocity = Vector3.zero;
    private Vector3 dragOrigin;

    void Start()
    {
        cam = GetComponent<Camera>();
        targetPosition = transform.position;
    }

    void Update()
    {
        HandleKeyboardMovement();
        HandleMouseDrag();
        HandleZoom();

        // Плавное движение
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, moveSmooth);
        ClampPosition();
    }

    // ----------------- Keyboard movement -----------------

    void HandleKeyboardMovement()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        // Чем больше zoomLevel, тем меньше скорость (обратная зависимость)
        float zoomFactor = 1f / zoomLevel;
        float moveSpeed = baseMoveSpeed * zoomFactor;

        Vector3 move = new Vector3(moveX, moveY, 0f).normalized;
        targetPosition += move * moveSpeed * Time.deltaTime;
    }

    // ----------------- Mouse drag -----------------

    void HandleMouseDrag()
    {
        if (Input.GetMouseButtonDown(2))
            dragOrigin = Input.mousePosition;

        if (Input.GetMouseButton(2))
        {
            Vector3 difference = cam.ScreenToViewportPoint(Input.mousePosition - dragOrigin);

            // При большом зуме камера движется медленнее
            float zoomFactor = 1f / zoomLevel;
            Vector3 move = new Vector3(
                -difference.x * dragSpeed * zoomFactor,
                -difference.y * dragSpeed * zoomFactor,
                0f
            );

            targetPosition += move;
            dragOrigin = Input.mousePosition;
        }
    }

    // ----------------- Zoom -----------------

    void HandleZoom()
    {
        var scrollWheelInput = Input.GetAxis("Mouse ScrollWheel");
        if (scrollWheelInput != 0)
        {
            zoomLevel += Mathf.RoundToInt(scrollWheelInput * 10);
            zoomLevel = Mathf.Clamp(zoomLevel, 1, 3);

            // Pixel-perfect масштаб
            pixelPerfectCamera.refResolutionX = Mathf.FloorToInt(Screen.width / zoomLevel);
            pixelPerfectCamera.refResolutionY = Mathf.FloorToInt(Screen.height / zoomLevel);
        }
    }

    // ----------------- Bounds -----------------

    void ClampPosition()
    {
        float vertExtent = cam.orthographicSize;
        float horzExtent = vertExtent * cam.aspect;

        float minX = minBounds.x + horzExtent;
        float maxX = maxBounds.x - horzExtent;
        float minY = minBounds.y + vertExtent;
        float maxY = maxBounds.y - vertExtent;

        targetPosition.x = Mathf.Clamp(targetPosition.x, minX, maxX);
        targetPosition.y = Mathf.Clamp(targetPosition.y, minY, maxY);
    }

    // ----------------- Gizmos -----------------

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 center = new Vector3((minBounds.x + maxBounds.x) / 2f, (minBounds.y + maxBounds.y) / 2f, 0f);
        Vector3 size = new Vector3(maxBounds.x - minBounds.x, maxBounds.y - minBounds.y, 0f);
        Gizmos.DrawWireCube(center, size);
    }
}
