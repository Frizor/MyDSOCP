using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 2f;
    public float orbitDistance = 5f;
    private Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        float dist = Vector3.Distance(transform.position, player.position);
        if (dist > orbitDistance)
        {
            transform.position = Vector3.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
        }
        // Simplified orbit movement
    }
}
