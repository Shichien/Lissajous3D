using UnityEngine;

public class CameraOrbitController : MonoBehaviour
{
    [Tooltip("The transform the camera orbits around.")]
    public Transform target;

    [Tooltip("Orbit speed while dragging with the right mouse button.")]
    public float rotationSpeed = 3.0f;

    [Tooltip("Zoom speed controlled by the mouse wheel.")]
    public float zoomSpeed = 30.0f;

    [Tooltip("Pan speed controlled by W A S D.")]
    public float panSpeed = 5.0f;

    [Tooltip("Vertical move speed controlled by Space and Shift.")]
    public float verticalMoveSpeed = 5.0f;

    [Tooltip("Optional separate pivot for panning the view without moving the plotted curve.")]
    public Transform panPivot;

    [Tooltip("Minimum allowed distance to the target.")]
    public float minZoomDistance = 2.0f;

    [Tooltip("Maximum allowed distance to the target.")]
    public float maxZoomDistance = 80.0f;

    [Tooltip("How much each wheel step scales the zoom distance.")]
    public float zoomScalePerStep = 0.12f;

    [Tooltip("How quickly the current zoom catches up to the target zoom.")]
    public float zoomSmoothTime = 0.12f;

    private float currentDistance;
    private float targetDistance;
    private float zoomVelocity;
    private float x;
    private float y;
    private bool isDragging;
    private Vector3 lastMousePosition;

    private void Start()
    {
        if (target == null)
        {
            Debug.LogError("CameraOrbitController requires a target.");
            enabled = false;
            return;
        }

        if (panPivot == null)
        {
            panPivot = target;
        }

        Vector3 angles = transform.eulerAngles;
        x = angles.y;
        y = angles.x;

        currentDistance = Vector3.Distance(transform.position, target.position);
        targetDistance = currentDistance;
        maxZoomDistance = Mathf.Max(maxZoomDistance, currentDistance * 8f);
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        bool pointerOverHud = StandaloneHud.IsPointerOverPanel(Input.mousePosition);
        bool dragButtonPressed = Input.GetMouseButton(0) || Input.GetMouseButton(1) || Input.GetMouseButton(2);

        if (!pointerOverHud && dragButtonPressed)
        {
            if (!isDragging)
            {
                isDragging = true;
                lastMousePosition = Input.mousePosition;
            }

            Vector3 mouseDelta = Input.mousePosition - lastMousePosition;
            x += mouseDelta.x * rotationSpeed * 0.1f;
            y -= mouseDelta.y * rotationSpeed * 0.1f;
            y = ClampAngle(y, 10f, 90f);
            lastMousePosition = Input.mousePosition;
        }
        else
        {
            isDragging = false;
        }

        float scroll = 0f;
        if (!pointerOverHud)
        {
            scroll = Input.mouseScrollDelta.y;
            if (Mathf.Approximately(scroll, 0f))
            {
                scroll = Input.GetAxis("Mouse ScrollWheel") * 10f;
            }

            if (Mathf.Approximately(scroll, 0f))
            {
                scroll = StandaloneHud.ConsumePendingScrollInput();
            }
        }

        if (!Mathf.Approximately(scroll, 0f))
        {
            float zoomFactor = Mathf.Exp(-scroll * zoomScalePerStep);
            targetDistance *= zoomFactor;
        }

        targetDistance = Mathf.Clamp(targetDistance, minZoomDistance, maxZoomDistance);
        currentDistance = Mathf.SmoothDamp(currentDistance, targetDistance, ref zoomVelocity, zoomSmoothTime);

        Vector3 camForward = transform.forward;
        camForward.y = 0f;
        camForward.Normalize();

        Vector3 camRight = transform.right;
        camRight.y = 0f;
        camRight.Normalize();

        Transform movementPivot = panPivot != null ? panPivot : target;

        if (Input.GetKey(KeyCode.W))
        {
            movementPivot.Translate(camForward * panSpeed * Time.deltaTime, Space.World);
        }

        if (Input.GetKey(KeyCode.S))
        {
            movementPivot.Translate(-camForward * panSpeed * Time.deltaTime, Space.World);
        }

        if (Input.GetKey(KeyCode.A))
        {
            movementPivot.Translate(-camRight * panSpeed * Time.deltaTime, Space.World);
        }

        if (Input.GetKey(KeyCode.D))
        {
            movementPivot.Translate(camRight * panSpeed * Time.deltaTime, Space.World);
        }

        if (Input.GetKey(KeyCode.Space))
        {
            movementPivot.Translate(Vector3.up * verticalMoveSpeed * Time.deltaTime, Space.World);
        }

        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
        {
            movementPivot.Translate(Vector3.down * verticalMoveSpeed * Time.deltaTime, Space.World);
        }

        Quaternion rotation = Quaternion.Euler(y, x, 0f);
        Vector3 position = movementPivot.position - (rotation * Vector3.forward * currentDistance);

        transform.rotation = rotation;
        transform.position = position;
    }

    private float ClampAngle(float angle, float min, float max)
    {
        if (angle < -360f)
        {
            angle += 360f;
        }

        if (angle > 360f)
        {
            angle -= 360f;
        }

        return Mathf.Clamp(angle, min, max);
    }
}
