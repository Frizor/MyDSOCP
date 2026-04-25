using UnityEngine;

public class EnemyShip3D : MonoBehaviour
{
    public string enemyId;
    public string enemyType;
    public float maxShield = 80f; public float shield;
    public float maxArmor = 60f; public float armor;
    public float maxHull = 40f; public float hull;
    public float speed = 8f;
    public float damage = 8f;
    Transform target;
    SpaceCombatDirector3D director;

    public void Init(string id, string type, Transform t, float scale)
    {
        enemyId = id; enemyType = type; target = t;
        maxShield *= scale; shield = maxShield;
        maxArmor *= scale; armor = maxArmor;
        maxHull *= scale; hull = maxHull;
        speed *= 1f + (scale-1f)*0.3f;
    }

    public bool CanAttack(float range)
    {
        return target != null && Vector3.Distance(transform.position, target.position) <= range;
    }

    public float ConsumeAttack()
    {
        return damage;
    }

    public bool IsAlive() { return hull > 0f; }

    public bool TakeDamage(float amount)
    {
        float left = amount;
        if (shield > 0) { float d = Mathf.Min(shield, left); shield -= d; left -= d; }
        if (left > 0 && armor > 0) { float d = Mathf.Min(armor, left); armor -= d; left -= d; }
        if (left > 0) hull = Mathf.Max(0, hull - left);
        if (hull <= 0) Die();
        return hull <= 0;
    }

    void Die()
    {
        if (transform.parent != null) transform.SetParent(null);
        if (director == null)
        {
            // try find director in scene (use modern API when available)
#if UNITY_2020_1_OR_NEWER
            var d = UnityEngine.Object.FindFirstObjectByType<SpaceCombatDirector3D>();
#else
            var d = FindObjectOfType<SpaceCombatDirector3D>();
#endif
            director = d;
        }
        if (director != null) director.DeregisterEnemy(this);
        Destroy(gameObject);
    }

    public void SetDirector(SpaceCombatDirector3D d){ director = d; }

    void Update()
    {
        if (target == null) return;
        Vector3 dir = (target.position - transform.position).normalized;
        transform.position += dir * speed * Time.deltaTime;
        if (target != null)
        {
            Quaternion q = Quaternion.LookRotation(target.position - transform.position, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, q, Time.deltaTime * 4f);
        }
    }
}
