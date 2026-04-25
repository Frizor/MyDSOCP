using UnityEngine;

// Lightweight orbit camera: orbits around a target while right mouse button is held.
public class CameraOrbit : MonoBehaviour
{
    public Transform target;
    public float distance = 12f;
    public float yaw = 0f; public float pitch = 20f;
    public float yMinLimit = -40f; public float yMaxLimit = 80f;
    public float xSpeed = 120f; public float ySpeed = 120f;

    private bool dragging = false;
    private Vector3 lastMousePos;

    void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            dragging = true; lastMousePos = Input.mousePosition;
        }
        if (Input.GetMouseButtonUp(1)) dragging = false;
        if (dragging && target != null)
        {
            Vector3 delta = Input.mousePosition - lastMousePos;
            lastMousePos = Input.mousePosition;
            yaw += delta.x * 0.4f; pitch -= delta.y * 0.4f; pitch = Mathf.Clamp(pitch, yMinLimit, yMaxLimit);
        }
        if (target == null) return;
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 negDistance = new Vector3(0.0f, 0.0f, -distance);
        Vector3 position = target.position + rotation * negDistance;
        transform.position = position;
        transform.LookAt(target);
    }
}
