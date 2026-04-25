using UnityEngine;

// Simple fixed camera follow: locks camera to player's XY position with a constant Z offset.
public class CameraFollowFixed : MonoBehaviour
{
    public Transform target;
    public float zOffset = -10f;

    void LateUpdate()
    {
        if (target == null) return;
        var t = target.position;
        transform.position = new Vector3(t.x, t.y, zOffset);
        // Do not rotate with input; keep a fixed orientation
        transform.rotation = Quaternion.identity;
    }
}
