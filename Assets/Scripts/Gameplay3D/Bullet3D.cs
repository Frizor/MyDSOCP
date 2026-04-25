using UnityEngine;

public class Bullet3D : MonoBehaviour
{
    public float speed = 40f;
    public float lifeTime = 3f;
    Rigidbody rb;
    Vector3 dir;
    float timer;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;
    }

    public void Launch(Vector3 forward)
    {
        dir = forward.normalized;
        timer = 0f;
        transform.forward = dir;
    }

    void Update()
    {
        transform.position += dir * speed * Time.deltaTime;
        timer += Time.deltaTime;
        if (timer >= lifeTime) Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        var enemy = other.GetComponent<EnemyShip3D>();
        if (enemy != null)
        {
            if (enemy.TakeDamage(20f)) {
                // enemy destroyed
            }
        }
        Destroy(gameObject);
    }
}
