
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    public GameObject enemyPrefab; // The enemy you want to spawn
    public float spawnInterval = 10f; // Time between spawns

    void Start()
    {
        // Starts the repeating timer. (Function Name, Initial Delay, Repeat Rate)
        InvokeRepeating("Spawn", 2f, spawnInterval); 
    }

    void Spawn()
    {
        if (enemyPrefab != null)
        {
            // Spawns the enemy exactly where this spawner object is located
            Instantiate(enemyPrefab, transform.position, transform.rotation);
        }
        else
        {
            Debug.LogWarning("Enemy Spawner is missing the Enemy Prefab!");
        }
    }
}