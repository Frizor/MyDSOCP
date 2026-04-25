using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameObject playerPrefab;
    public List<GameObject> enemyPrefabs;
    
    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Instantiate player and start spawning
    }
}
