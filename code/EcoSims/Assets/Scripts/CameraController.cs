// Assets/Scripts/CameraController.cs
using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Camera))]

/// 2D Camera controller for top-down scenes.
/// Supports WASD panning, mouse panning and mousewheel zoom.
/// Restricting camera movement and zoom level is possible.
public class CameraController : MonoBehaviour
{
    [Header("Tilemap")]
    [Tooltip("Reference to the game Tilemap for dynamic bounds")]
    [SerializeField] private Tilemap tilemap;

    [Header("Pan Settings")]
    [Tooltip("Bewegungsgeschwindigkeit der Kamera beim Panning")]
    /// Amount of units the camera moves per second
    public float panSpeed = 20f;
    [Tooltip("Dicke des Bildschirmrandes für Maus-Panning (in Pixel)")]
    /// How close the mouse has to be to the edge of the screen to move the camera
    public float panBorderThickness = 10f;
    [Tooltip("Min/Max X für Kamera-Position")]
    /// How far the middle of the camera can move on the x axis
    public Vector2 panLimitX = new Vector2(0f, 100f);
    [Tooltip("Min/Max Y für Kamera-Position")]
    /// How far the middle of the camera can move on the y axis
    public Vector2 panLimitY = new Vector2(0f, 100f);

    [Header("Zoom Settings")]
    [Tooltip("Zoom-Geschwindigkeit (orthographicSize pro Scroll-Einheit)")]
    /// How fast the camera zooms
    public float scrollSpeed = 5f;
    [Tooltip("Min/Max Zoom (orthographicSize)")]
    /// Minimal amount of zoom
    public float minZoom = 5f;
    /// Maximum amount of zoom
    public float maxZoom = 20f;

    private Camera cam;

    private void Start()
    {
        cam = GetComponent<Camera>();
        if (!cam.orthographic)
            Debug.LogWarning("CameraController expects an Orthographic Camera.");

        if (tilemap == null)
            tilemap = FindObjectOfType<Tilemap>();

        if (tilemap != null)
        {
            var bounds = tilemap.localBounds;
            panLimitX = new Vector2(bounds.min.x, bounds.max.x);
            panLimitY = new Vector2(bounds.min.y, bounds.max.y);
        }
    }

    private void Update()
    {
        HandlePan();
        HandleZoom();
    }

    private void HandlePan()
    {
        Vector3 pos = transform.position;

        if (Input.GetKey(KeyCode.W) || Input.mousePosition.y >= Screen.height - panBorderThickness)
            pos.y += panSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.S) || Input.mousePosition.y <= panBorderThickness)
            pos.y -= panSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.D) || Input.mousePosition.x >= Screen.width - panBorderThickness)
            pos.x += panSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.A) || Input.mousePosition.x <= panBorderThickness)
            pos.x -= panSpeed * Time.deltaTime;

        pos.x = Mathf.Clamp(pos.x, panLimitX.x, panLimitX.y);
        pos.y = Mathf.Clamp(pos.y, panLimitY.x, panLimitY.y);

        transform.position = pos;
    }

    private void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Approximately(scroll, 0f)) return;

        float newSize = cam.orthographicSize - scroll * scrollSpeed;
        cam.orthographicSize = Mathf.Clamp(newSize, minZoom, maxZoom);
    }
}
