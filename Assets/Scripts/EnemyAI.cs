using UnityEngine;
using System;

public class EnemyAI : MonoBehaviour
{
    [Header("Base Stats")]
    public float baseDamage = 12f;
    public float attackCooldown = 1.4f;
    
    [Header("Current Stats")]
    public float shield;
    public float armor;
    public float hull;

    private float attackTimer;
    private Transform playerTransform;

    void Awake()
    {
        // Initialize stats based on scale/level in a real scenario.
        shield = 150f;
        armor = 120f;
        hull = 100f;
        attackTimer = Random.Range(0, 0.8f);
    }

    void Start()
    {
        // Find the player automatically on start
        GameObject playerObj = GameObject.FindObjectOfType<PlayerController>()?.gameObject;
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
    }

    public void Update(float deltaTime, Vector3 playerPosition)
    {
        // 1. Movement Logic (Orbit/Tracking - replicating JS complexity is hard, simplified to basic pursuit)
        Vector3 targetPos = playerTransform.position;
        Vector3 currentPos = transform.position;
        
        Vector3 directionToPlayer = (targetPos - currentPos).normalized;

        // Simplified movement: Move towards the player slowly
        float moveSpeed = 90f * Time.deltaTime; // Base speed scaling
        transform.Translate(directionToPlayer * moveSpeed);


        // 2. Combat Logic
        attackTimer += deltaTime;

        if (attackTimer >= attackCooldown)
        {
            AttackPlayer();
            attackTimer = 0f;
        }
    }

    private void AttackPlayer()
    {
        float damage = baseDamage;
        // Simulate the hit logic and call PlayerController.TakeDamage() on the player instance
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.TakeDamage(damage);
            Debug.Log($"Enemy attacked! Dealt {damage:F0} damage to the player.");
        }
    }

    public bool IsAlive()
    {
        return hull > 0;
    }
}