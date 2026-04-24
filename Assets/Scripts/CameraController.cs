using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float zoomSpeed = 50f;  // 缩放速度
    public float minZoom = 1f;   // 从 50 改成 1，最小缩放值
    public float maxZoom = 1000f;  // 最大缩放值

    public float mapWidth = 500f;  // 地图宽度
    public float mapHeight = 1000f; // 地图高度
    public float boundaryPadding = 0f; // 边界内边距

    private Camera cam;
    private Vector3 dragOrigin;
    private bool isDragging;

    void Start()
    {
        cam = GetComponent<Camera>();
    }

    void Update()
    {
        HandleMouseInput();
    }

    void HandleMouseInput()
    {
        // 鼠标左键拖拽平移
        if (Input.GetMouseButtonDown(0))
        {
            dragOrigin = Input.mousePosition;
            isDragging = true;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }
        else if (isDragging && Input.GetMouseButton(0))
        {
            Vector3 currentPosition = Input.mousePosition;
            Vector3 diff = dragOrigin - currentPosition;
            Vector3 move = new Vector3(diff.x * moveSpeed * Time.deltaTime, 0, diff.y * moveSpeed * Time.deltaTime);

            Vector3 newPosition = transform.position + move;
            newPosition = ClampCameraPosition(newPosition);

            transform.position = newPosition;
            dragOrigin = currentPosition;
        }

        // 滚轮缩放
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0)
        {
            cam.orthographicSize += scroll * zoomSpeed;
            cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, minZoom, maxZoom);
        }
    }

    Vector3 ClampCameraPosition(Vector3 position)
    {
        // 限制摄像机在地图范围内
        float minX = -mapWidth / 2 + boundaryPadding;
        float maxX = mapWidth / 2 - boundaryPadding;
        float minZ = -mapHeight / 2 + boundaryPadding;
        float maxZ = mapHeight / 2 - boundaryPadding;

        float clampedX = Mathf.Clamp(position.x, minX, maxX);
        float clampedZ = Mathf.Clamp(position.z, minZ, maxZ);

        return new Vector3(clampedX, position.y, clampedZ);
    }
}