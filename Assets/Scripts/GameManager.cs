using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class GameManager : MonoBehaviour
{
    [Header("Ссылки")]
    // Перетащите сюда компонент игрока в Инспекторе!
    public PlayerController player; 
    // Трансформ, который является родителем всех объектов на сцене (например, Canvas)
    public Transform gameCanvasTransform;

    [Header("Игровые элементы")]
    public List<EnemyController> enemies = new List<EnemyController>();
    public List<Bullet> bullets = new List<Bullet>();
    public List<Module> modules = new List<Module>();
    
    private GameObject targetObject; 

    // Переменные состояния игрового цикла
    private float lastTime;
    private bool gameOver = false;
    private bool paused = false;
    private bool perkPending = false;
    private float wave = 1f;        
    private bool gateActive = false; 

    void Start()
    {
        if (player == null)
        {
            Debug.LogError("PlayerController не назначен в GameManager. Проверьте Инспектор!");
        }
        
        InitModules();
        SpawnWave();
        Cursor.lockState = CursorLockMode.Locked; 
        Debug.Log("Game Initialized: Готов к бою!");
    }

    void Update()
    {
        if (gameOver || paused) return;

        float dt = Time.deltaTime; 
        lastTime = Time.time; 

        UpdatePlayer(dt);
        UpdateEnemies(dt);
        UpdateModules(dt);
        UpdateBullets(dt);
        CheckWaveCompletion();
        UpdateUI();
    }


    // ============================================
    // Логика Игры
    // ============================================

    private void InitModules()
    {
        modules.Clear();
        modules.Add(new Module("Гибридная пушка", "1", "weapon", new ModuleConfig { optimal = 220f, falloff = 180f, damage = 28f, capPerShot = 22f, rof = 0.9f }));
        modules.Add(new Module("Shield Booster", "2", "shieldRep", new ModuleConfig { repAmount = 40f, capPerSec = 28f, cooldown = 0.5f });
        modules.Add(new Module("Armor Repairer", "3", "armorRep", new ModuleConfig { repAmount = 35f, capPerSec = 24f, cooldown = 0.6f });
        modules.Add(new Module("Afterburner", "4", "afterburner", new ModuleConfig { speedBonus = 1.7f, capPerSec = 18f }));
    }

    private void SpawnWave()
    {
        enemies.Clear();
        int count = 3 + Mathf.FloorToInt(wave * 1.3f);
        float levelScale = 0.8f + wave * 0.3f;

        for (int i = 0; i < count; i++)
        {
            float angle = (i / (float)count) * Mathf.PI * 2;
            float dist = 350f + Random.Range(-150f, 150f);
            Vector3 spawnPos = player.transform.position + new Vector3(Mathf.Cos(angle) * dist, 0, Mathf.Sin(angle) * dist).normalized * dist;
            
            GameObject enemyObj = new GameObject($"Enemy_{wave*100+i}");
            var enemyScript = enemyObj.AddComponent<EnemyController>();
            enemyScript.Initialize(player.transform, $"E-{wave*100+i}", "Frigate", spawnPos, levelScale);

            enemies.Add(enemyScript);
        }
        Debug.Log($"🌌 Волна {wave}: {enemies.Count} противников");
    }

    void UpdatePlayer(float dt)
    {
        if (!player.IsAlive()) return;

        float dx = 0, dy = 0;
        if (Input.GetKey(KeyCode.W)) dy += 1;
        if (Input.GetKey(KeyCode.S)) dy -= 1;
        if (Input.GetKey(KeyCode.A)) dx -= 1;
        if (Input.GetKey(KeyCode.D)) dx += 1;

        Vector3 moveDirection = new Vector3(dx, 0, dy).normalized;
        player.Move(moveDirection * player.speed * player.speedMultiplier * dt);
        player.UpdateCapacitor(dt);

        if (Input.GetKeyDown(KeyCode.G) && gateActive)
        {
            WarpToNextLevel();
        }
    }

    void UpdateEnemies(float dt)
    {
        for (int i = enemies.Count - 1; i >= 0; i--) 
        {
            EnemyController enemy = enemies[i];
            if (!enemy.IsAlive()) 
            {
                HandleEnemyDeath(enemy);
                continue;
            }

            // Враг должен знать позицию игрока, поэтому передаем ее явно
            enemy.Update(dt, player.transform.position);

            float dist = Vector3.Distance(enemy.transform.position, player.transform.position);
            if (dist < 280f && enemy.CanAttack() && player.IsAlive())
            {
                player.TakeDamage(enemy.GetDamage());
                Debug.Log($"Враг {enemy.EnemyID} наносит {enemy.GetDamage():F0} урона!");
                enemy.ResetAttack();
            }
        }
    }

    void UpdateModules(float dt)
    {
        for (int i = 0; i < modules.Count; i++)
        {
            Module mod = modules[i];
            if (!mod.IsActive) continue;

            // Логика модулей и выстрелов остается здесь...
        }
        player.speedMultiplier = modules.Any(m => m.Type == "afterburner" && m.IsActive) 
            ? player.speedMultiplier 
            : 1.0f;
    }

    void FireWeapon(Module mod)
    {
        if (targetObject == null) return;
        EnemyController targetEnemy = targetObject.GetComponent<EnemyController>();
        if (targetEnemy == null || !targetEnemy.IsAlive()) return;

        float dist = Vector3.Distance(player.transform.position, targetObject.transform.position);
        float hitChance = 1.0f;
        
        if (dist > mod.Config.optimal)
        {
            float exponent = Mathf.Pow((dist - mod.Config.optimal) / mod.Config.falloff, 2);
            hitChance = Mathf.Pow(0.5f, exponent);
        }

        if (Random.value < hitChance)
        {
            // Предполагаем, что префаб пули находится на враге или в ресурсах
            targetEnemy.GetComponent<Bullet>()?.gameObject; // Используем это место для проверки логики
            Debug.Log($"🎯 Попадание в {targetEnemy.EnemyID}");
        }
        else
        {
            Debug.Log($"❌ Промах по {targetEnemy.EnemyID}");
        }
    }

    void HandleEnemyDeath(EnemyController enemy)
    {
        Debug.Log($"{enemy.EnemyID} уничтожен");
        player.AddXP(40f + (wave * 8));
        enemies.Remove(enemy);

        if (targetObject != null && targetObject.GetComponent<EnemyController>() == enemy)
        {
            SetTarget(null);
        }
        
        // Важно: Уничтожаем GameObject, чтобы избежать утечек памяти в сцене
        Destroy(enemy.gameObject); 
    }

    void CheckWaveCompletion()
    {
        if (enemies.Count == 0 && !gateActive)
        {
            gateActive = true;
            Debug.Log("🌀 Варп-гейт активирован! Нажмите G для прыжка");
        }
    }

    public void SetTarget(EnemyController enemy)
    {
        if (enemy == null || !enemy.IsAlive())
        {
            targetObject = null;
            Debug.Log("Цель сброшена.");
        }
        else
        {
            targetObject = enemy.gameObject;
            Debug.Log($"🎯 Цель захвачена: {enemy.EnemyID}");
        }
    }

    void UpdateUI()
    {
        if (player != null)
        {
            // В реальной игре здесь будет логика обновления HUD через UI компоненты
            // Для отладки выводим в консоль, что система жива.
            Debug.Log($"--- HUD Update --- | Cap: {player.GetCapPercentage():F1}% | Level: {player.level}");
        }
    }

    void WarpToNextLevel()
    {
        if (!gateActive) return;
        wave++;
        player.ResetStats(); 
        SpawnWave();
        SetTarget(null);
        Debug.Log($"🚀 Прыжок в сектор уровня {wave}");
    }
    
    void OnDestroy()
    {
        // Очистка ресурсов при закрытии сцены
        foreach (var enemy in enemies)
        {
            if (enemy != null) Destroy(enemy.gameObject);
        }
        enemies.Clear();
    }
}