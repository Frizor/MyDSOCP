using UnityEngine;

public class SimpleCameraFollow3D : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 5.5f, -13f);
    public float followLerp = 8f;
    public float lookLerp = 10f;
    public float rotateSpeed = 160f;
    public float tiltSpeed = 130f;
    public float minDistance = 6f;
    public float maxDistance = 35f;
    public float zoomSpeed = 6f;

    float yaw;
    float pitch = 25f;

    void LateUpdate()
    {
        if (target == null) return;

        if (Input.GetMouseButton(1))
        {
            yaw += Input.GetAxis("Mouse X") * rotateSpeed * Time.deltaTime;
            pitch -= Input.GetAxis("Mouse Y") * tiltSpeed * Time.deltaTime;
            pitch = Mathf.Clamp(pitch, -30f, 85f);
        }

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            float curDist = offset.magnitude;
            curDist -= scroll * zoomSpeed;
            curDist = Mathf.Clamp(curDist, minDistance, maxDistance);
            offset = offset.normalized * curDist;
        }

        Quaternion orbit = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 desired = target.position + orbit * offset;
        transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * followLerp);

        Quaternion look = Quaternion.LookRotation(target.position + Vector3.up * 1.5f - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, Time.deltaTime * lookLerp);
    }
}
