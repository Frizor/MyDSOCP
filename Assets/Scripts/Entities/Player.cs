using UnityEngine;

public class Player : MonoBehaviour
{
    public ShipData stats;
    public float shield;
    public float armor;
    public float hull;
    public float capacitor;

    void Start()
    {
        shield = stats.maxShield;
        armor = stats.maxArmor;
        hull = stats.maxHull;
        capacitor = stats.maxCapacitor;
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        transform.Translate(new Vector3(h, v, 0) * stats.speed * Time.deltaTime);
    }

    public void TakeDamage(float amount)
    {
        // Simple damage logic (shield -> armor -> hull)
        // ...
    }
}
