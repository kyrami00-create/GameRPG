using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private Vector3 offset = new Vector3(0, 0, -10);

    [Header("Zoom")]
    [SerializeField] private float minZoom = 8f;
    [SerializeField] private float zoomSpeed = 2f;
    [SerializeField] private float zoomSmoothSpeed = 5f;

    private Camera cam;
    private float targetZoom;
    private float maxZoom;

    private void Start()
    {
        cam = GetComponent<Camera>();
        maxZoom = cam.orthographicSize;
        targetZoom = cam.orthographicSize;
    }

    private void Update()
    {
        // Зум колёсиком мыши
        float scroll = Mouse.current.scroll.ReadValue().y;
        if (Mathf.Abs(scroll) > 0.01f)
        {
            targetZoom -= scroll * zoomSpeed * 0.1f;
            targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);
        }

        // Плавное изменение зума
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetZoom, zoomSmoothSpeed * Time.deltaTime);
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 lookPoint = target.position + Vector3.up * 1.9f; 

        Vector3 desiredPosition = lookPoint + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        transform.position = smoothedPosition;
    }
}