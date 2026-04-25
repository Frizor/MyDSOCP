using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Stats")]
    public float maxShield = 150f; public float shield;
    public float maxArmor = 120f; public float armor;
    public float maxHull = 100f; public float hull;

    [Header("Combat")]
    public float damage = 12f;
    public float attackCooldown = 1.4f;
    private float attackTimer;
    public float speed = 90f;

    [Header("Movement")]
    public float orbitDistance = 250f;
    public float orbitSpeedMultiplier = 1.0f; // Controls how fast the enemy orbits
    private float currentAngle = 0f;

    void Start()
    {
        shield = maxShield;
        armor = maxArmor;
        hull = maxHull;
        attackTimer = Random.Range(0, 0.8f);
    }

    void Update()
    {
        UpdateMovement();
        // Attack logic will be handled by the GameManager or a dedicated Combat component
    }

    private void UpdateMovement()
    {
        // Simplified movement: keeps enemy orbiting around a central point (GameManager's player position)
        // In a real scenario, this needs to account for the target player's movement.
        transform.position = new Vector3(
            Mathf.Cos(currentAngle) * orbitDistance + transform.parent.GetComponent<Transform>().position.x,
            Mathf.Sin(currentAngle) * orbitDistance + transform.parent.GetComponent<Transform>().position.y,
            0);

        currentAngle += Time.deltaTime * orbitSpeedMultiplier;
    }

    public void TakeDamage(float amount)
    {
        float remaining = amount;
        if (shield > 0)
        {
            float d = Mathf.Min(shield, remaining);
            shield -= d; remaining -= d;
        }
        if (remaining > 0 && armor > 0)
        {
            float d = Mathf.Min(armor, remaining);
            armor -= d; remaining -= d;
        }
        if (remaining > 0)
        {
            hull = Mathf.Max(0, hull - remaining);
        }

        Debug.Log($"{gameObject.name} took {amount:F1} damage. Hull left: {Mathf.Max(0, hull):F1}");
    }

    public bool IsAlive()
    {
        return hull > 0;
    }
}