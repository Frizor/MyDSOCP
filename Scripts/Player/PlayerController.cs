using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Stats")]
    public float maxShield = 400f; public float shield;
    public float maxArmor = 300f; public float armor;
    public float maxHull = 200f; public float hull;

    [Header("Capacitor & Energy")]
    public float maxCap = 1000f; public float capacitor;
    public float capRechargeTime = 120f; // Seconds for full recharge at optimal charge rate
    private float currentSpeed = 280f;

    [Header("Progression")]
    public int level = 1;
    public float xp = 0f; public float xpToNext = 100f;
    
    // Modules (Assumes Module scripts exist)
    public Module[] modules; 

    private Vector3 moveDirection;
    private float lastTime;

    void Start()
    {
        shield = maxShield;
        armor = maxArmor;
        hull = maxHull;
        capacitor = maxCap;
        lastTime = Time.time;
    }

    void Update()
    {
        float deltaTime = Time.deltaTime;
        moveDirection = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical")).normalized;

        // Movement
        transform.position += moveDirection * currentSpeed * deltaTime;

        // Capacitor Recharge
        UpdateCapacitor(deltaTime);

        // Module Updates (Needs to be called by a central Game Manager)
    }

    public void TakeDamage(float amount)
    {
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

        if (hull <= 0)
        {
            Debug.Log("Ship Destroyed!");
        }
    }

    public bool ConsumeCapacitor(float amount)
    {
        if (capacitor >= amount)
        {
            capacitor -= amount;
            return true;
        }
        return false;
    }

    void UpdateCapacitor(float deltaTime)
    {
        if (capacitor < maxCap)
        {
            // Simplified recharge rate based on JS logic approximation: 2.8 * capPercent * (1 - capPercent)
            float capPercent = capacitor / maxCap;
            float rechargeFactor = Mathf.Max(0.1f, 2.8f * capPercent * (1f - capPercent));
            // Max recharge per second is roughly (maxCap / capRechargeTime) * constant factor. Let's use a fixed rate for simplicity here.
            float maxRechargePerSec = 50; // Adjusted arbitrary value for Unity scale
            float regen = maxRechargePerSec * rechargeFactor * deltaTime;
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

    void LevelUp()
    {
        level++;
        xp -= xpToNext;
        xpToNext = Mathf.Floor(xpToNext * 1.5f);
        maxHull += 30f; hull = maxHull;
        maxArmor += 40f; armor = maxArmor;
        maxShield += 50f; shield = maxShield;
        Debug.Log($"Level Up! New Level: {level}");
        // Trigger UI/Perk selection logic here (needs Game Manager)
    }

    public void Move(Vector3 direction, float speed)
    {
        transform.position += direction * speed * Time.deltaTime;
    }
}