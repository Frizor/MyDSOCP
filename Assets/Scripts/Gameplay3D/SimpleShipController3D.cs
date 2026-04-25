using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SimpleShipController3D : MonoBehaviour
{
    public float moveSpeed = 18f;
    public float rotationSpeed = 150f;
    public float boostMultiplier = 1.8f;
    public float turnRate = 3f;

    Rigidbody rb;
    Vector3 moveTarget;
    bool hasMoveTarget;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.linearDamping = 3f;
        rb.angularDamping = 5f;
    }

    public void SetMoveTarget(Vector3 worldPosition)
    {
        moveTarget = worldPosition;
        moveTarget.y = transform.position.y;
        hasMoveTarget = true;
    }

    public void ClearMoveTarget()
    {
        hasMoveTarget = false;
    }

    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        float boost = Input.GetKey(KeyCode.LeftShift) ? boostMultiplier : 1f;

        Vector3 moveDir;
        if (hasMoveTarget && Mathf.Abs(h) < 0.1f && Mathf.Abs(v) < 0.1f)
        {
            Vector3 toTarget = moveTarget - transform.position;
            if (toTarget.magnitude > 3f)
            {
                moveDir = toTarget.normalized;
                if (moveDir.magnitude > 0.1f)
                {
                    Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
                    rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRot, Time.deltaTime * turnRate));
                }
                rb.AddForce(moveDir * (moveSpeed * boost), ForceMode.Acceleration);
            }
            else
            {
                hasMoveTarget = false;
                rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, Vector3.zero, Time.deltaTime * 2f);
            }
        }
        else
        {
            hasMoveTarget = false;
            moveDir = (transform.forward * v + transform.right * h);
            if (moveDir.magnitude > 0.1f)
            {
                rb.AddForce(moveDir.normalized * (moveSpeed * boost), ForceMode.Acceleration);
                if (v > 0.1f)
                {
                    Quaternion targetRot = Quaternion.LookRotation(moveDir.normalized, Vector3.up);
                    rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRot, Time.deltaTime * turnRate * 0.5f));
                }
            }
        }

        float yaw = 0f;
        if (Input.GetKey(KeyCode.Q)) yaw = -1f;
        if (Input.GetKey(KeyCode.E)) yaw = 1f;
        if (Mathf.Abs(yaw) > 0.1f)
            rb.AddTorque(Vector3.up * (yaw * rotationSpeed), ForceMode.Acceleration);
    }
}
