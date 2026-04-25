using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    public PlayerController player; // Assume a PlayerController exists or is attached to this GameObject
    public Transform spawnPoint; // Point where new enemies appear

    [Header("Module Configuration")]
    public ModuleConfig[] moduleConfigs; // Array of all possible modules (1-4)

    private List<EnemyController> activeEnemies = new List<EnemyController>();
    private List<Bullet> activeBullets = new List<Bullet>();
    private int currentWave = 0;
    private bool isGameActive = true;
    private float waveTimer = 0f;
    public float timeBetweenWaves = 15.0f;

    void Start()
    {
        // Initialize player and modules (assuming PlayerController handles self-setup)
        if (player == null)
        {
            Debug.LogError("PlayerController reference is missing on GameManager.");
            enabled = false;
            return;
        }

        // Initialize Modules/Equipment slots
        SetupModules(); 
        SpawnWave(1);
    }

    void Update()
    {
        if (!isGameActive) return;

        // --- Combat Loop ---
        HandlePlayerInput();
        UpdateEnemies(Time.deltaTime);
        UpdateModules(Time.deltaTime);
        UpdateBullets(Time.deltaTime);
        CheckWaveCompletion();
        
        // Render/UI updates would happen here in a full Unity implementation
    }

    void SetupModules()
    {
        // In a proper system, this would dynamically link UI elements or components.
        Debug.Log("Module System Initialized.");
    }

    void SpawnWave(int waveNumber)
    {
        currentWave = waveNumber;
        activeEnemies.Clear();
        for (int i = 0; i < 3 + Mathf.FloorToInt(waveNumber * 1.3f); i++)
        {
            // Simple spawning logic: place enemies around the spawn point
            float angle = (i / (3 + Mathf.FloorToInt(waveNumber * 1.3f))) * Mathf.PI * 2;
            Vector3 position = spawnPoint.position + new Vector3(Mathf.Cos(angle) * 350, Mathf.Sin(angle) * 350, 0);
            
            EnemyController enemy = Instantiate(enemyPrefab, position, Quaternion.identity).GetComponent<EnemyController>();
            if (enemy != null)
            {
                // Set wave-based stats if needed
                enemy.maxShield = Mathf.RoundToInt(150f * (0.8f + waveNumber * 0.3f));
                // ... set other stats
                activeEnemies.Add(enemy);
            }
        }
        Debug.Log($"--- Wave {currentWave} started! {activeEnemies.Count} enemies spawned. ---");
    }

    void UpdateEnemies(float dt)
    {
        foreach (var enemy in activeEnemies)
        {
            // Pass player position for accurate orbital movement simulation
            enemy.transform.position = Vector3.MoveTowards(enemy.transform.position, player.transform.position, enemy.speed * dt);
            
            // Simplified combat check: if close enough, attack
            if (Vector3.Distance(enemy.transform.position, player.transform.position) < 280f && enemy.GetAttackCooldown() <= dt)
            {
                player.TakeDamage(enemy.damage);
                enemy.ResetAttack(); // Prevent immediate re-attack
            }
        }
    }

    void UpdateModules(float dt)
    {
        // Module logic (e.g., Shield Booster, Afterburner) would go here
    }

    void UpdateBullets(float dt)
    {
        // Bullet update/collision detection loop
    }

    void HandlePlayerInput()
    {
        // 1. Movement (WASD input handling for PlayerController)
        // player.Move(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"), Time.deltaTime);

        // 2. Module Activation (Key press detection)
        if (Input.GetKeyDown(KeyCode.Alpha1)) { /* Activate Shield Booster */ }
    }

    void CheckWaveCompletion()
    {
        if (activeEnemies.Count == 0 && Mathf.Approximately(waveTimer, timeBetweenWaves))
        {
            Debug.Log("Wave cleared! Preparing Warp Gate.");
            // Logic to activate warp gate and wait for player input (G key)
        }
    }

    public void WarpToNextLevel()
    {
        currentWave++;
        SpawnWave(currentWave);
    }
}