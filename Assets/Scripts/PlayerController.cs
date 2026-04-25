using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Base Stats")]
    public float baseSpeed = 280f;
    public float maxShield = 400f;
    public float maxArmor = 300f;
    public float maxHull = 200f;
    public float maxCap = 1000f;

    [Header("Current Stats")]
    public float shield;
    public float armor;
    public float hull;
    public float capacitor;
    
    [Header("Progression")]
    public int level = 1;
    public float xp = 0f;
    public float xpToNext = 100f;

    private float speedMult = 1.0f;
    private bool isAlive = true;

    void Start()
    {
        // Initialize stats on start
        shield = maxShield;
        armor = maxArmor;
        hull = maxHull;
        capacitor = maxCap;
    }

    void Update()
    {
        if (!isAlive) return;

        HandleInput();
        UpdateCapacitor(Time.deltaTime);

        // Apply movement (simple physics simulation based on input)
        Vector3 moveDirection = new Vector3(0, 0, 1).normalized; // Assuming Z is forward/movement axis
        if (Input.GetKey(KeyCode.W)) moveDirection += Vector3.forward;
        if (Input.GetKey(KeyCode.S)) moveDirection -= Vector3.forward;
        // Using A/D for strafing relative to player's facing direction would be better, 
        // but sticking to basic input translation of the JS example:
        if (Input.GetKey(KeyCode.A)) moveDirection += Vector3.left;
        if (Input.GetKey(KeyCode.D)) moveDirection += Vector3.right;

        moveDirection = moveDirection.normalized;
        transform.Translate(moveDirection * baseSpeed * speedMult * Time.deltaTime);

        // Simulate combat update (this should be handled by the GameManager calling an 'Update' method)
    }

    void HandleInput()
    {
        // Placeholder for module activation logic based on key presses 1-4
    }

    public void TakeDamage(float amount)
    {
        if (!isAlive || amount <= 0) return;

        float remaining = amount;
        if (shield > 0)
        {
            float shieldDmg = Mathf.Min(shield, remaining);
            shield -= shieldDmg;
            remaining -= shieldDmg;
        }
        if (remaining > 0 && armor > 0)
        {
            float armorDmg = Mathf.Min(armor, remaining);
            armor -= armorDmg;
            remaining -= armorDmg;
        }
        if (remaining > 0)
        {
            hull = Mathf.Max(0, hull - remaining);
        }

        CheckDeath();
    }

    private void CheckDeath()
    {
        if (hull <= 0 && isAlive)
        {
            isAlive = false;
            Debug.Log("Player destroyed! Game Over.");
            // Trigger game over sequence here
        }
    }

    public bool ConsumeCap(float amount)
    {
        if (capacitor >= amount)
        {
            capacitor -= amount;
            return true;
        }
        return false;
    }

    public void UpdateCapacitor(float dt)
    {
        // Simplified capacitor recharge logic
        if (capacitor < maxCap && !gameObject.GetComponent<ModuleSystem>().IsActive())
        {
             // Placeholder for complex JS formula translation
            float regen = 10 * dt; // Simple fixed rate for now
            capacitor = Mathf.Min(maxCap, capacitor + regen);
        }
    }

    public void AddXP(float amount)
    {
        xp += amount;
        while (xp >= xpToNext && level < 99)
        {
            LevelUp();
        }
    }

    private void LevelUp()
    {
        level++;
        xp -= xpToNext;
        xpToNext = Mathf.Floor(xpToNext * 1.5f);
        maxHull += 30; hull = maxHull;
        maxArmor += 40; armor = maxArmor;
        maxShield += 50; shield = maxShield;

        Debug.Log($"Level Up! Reached level {level}.");
        // ShowPerkSelection(); // Call UI/Modal logic here
    }

    public bool IsAlive()
    {
        return hull > 0;
    }
}