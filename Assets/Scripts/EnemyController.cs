using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class EnemyController : MonoBehaviour
{
    [Header("Базовые характеристики")]
    // Эти базовые значения будут масштабироваться в зависимости от волны
    private float baseDamage = 12f;
    private float attackCooldown = 1.4f;
    
    // Текущие характеристики
    public float shield;
    public float armor;
    public float hull;

    [Header("Идентификация")]
    public string EnemyID;
    public string TypeName;

    private float attackTimer;
    private Transform playerTransform;

    void Awake()
    {
        attackTimer = Random.Range(0, 0.8f);
    }

    // Метод инициализации, вызывается GameManager при спавне волны
    public void Initialize(Transform initialPlayerPosition, string id, string typeName, Vector3 startPos, float levelScale)
    {
        EnemyID = id;
        TypeName = typeName;
        transform.position = startPos;

        // Расчет стартовых характеристик с учетом масштаба уровня
        shield = Mathf.FloorToInt(150f * levelScale);
        armor = Mathf.FloorToInt(120f * levelScale);
        hull = Mathf.FloorToInt(100f * levelScale);

        // Находим игрока, чтобы начать расчет ИИ
        playerTransform = GameObject.FindObjectOfType<PlayerController>()?.transform;
    }

    void Update()
    {
        if (GetComponent<Bullet>() != null && GetComponent<Bullet>().IsActive()) return; 
        
        // Проверка наличия игрока перед началом цикла
        if (playerTransform == null) return;

        // 1. Движение: Стремится к игроку
        Vector3 currentPos = transform.position;
        Vector3 directionToPlayer = (playerTransform.position - currentPos).normalized;

        float moveSpeed = 90f * Time.deltaTime; 
        transform.Translate(directionToPlayer * moveSpeed);


        // 2. Боевая логика
        attackTimer += Time.deltaTime;

        if (attackTimer >= attackCooldown)
        {
            AttackPlayer();
            attackTimer = 0f;
        }
    }

    private void AttackPlayer()
    {
        // Предполагаем, что PlayerController существует и доступен
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null && player.IsAlive())
        {
            float damage = GetDamage(); 
            player.TakeDamage(damage);
            Debug.Log($"Враг {EnemyID} наносит {damage:F0} урона!");
        }
    }

    public bool CanAttack() { return attackTimer >= attackCooldown; }
    public void ResetAttack() { this.attackTimer = 0f; }

    // Получение урона, масштабированный по оставшемуся корпусу (простая модель)
    public float GetDamage() 
    { 
        return baseDamage * Mathf.Max(1.0f, (float)(hull / 100f)); 
    }

    public bool IsAlive() { return hull > 0; }

    // Метод для получения трансформ цели извне
    public Transform GetTransform() { return transform; }
    
    // Публичный метод для имитации смерти, вызываемый GameManager'ом
    public void Die()
    {
        Debug.Log($"{EnemyID} уничтожен!");
    }
}