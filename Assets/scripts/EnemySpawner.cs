using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform player;
    public float spawnRadius = 30f;
    public float minDistance = 10f;
    public int initialEnemies = 10; // liczba przeciwników na start

    void Start()
    {
        // spawnujemy od razu początkowych 10 przeciwników
        SpawnInitialEnemies();

        // startujemy korutynę spawnu wrogów w czasie
        StartCoroutine(SpawnEnemiesRoutine());
    }

    void SpawnInitialEnemies()
    {
        for (int i = 0; i < initialEnemies; i++)
        {
            Vector2 randomPos;
            float distance;

            do
            {
                randomPos = (Vector2)player.position + Random.insideUnitCircle * spawnRadius;
                distance = Vector2.Distance(randomPos, player.position);
            }
            while (distance < minDistance);

            Instantiate(enemyPrefab, randomPos, Quaternion.identity);
        }
    }

    IEnumerator SpawnEnemiesRoutine()
    {
        float elapsedTime = 0f;
        float spawnInterval = 3f; // początkowy odstęp po wstępnym spawnie

        while (true)
        {
            // czekamy początkowy odstęp
            yield return new WaitForSeconds(spawnInterval);

            // losujemy pozycję nowego wroga
            Vector2 randomPos;
            float distance;

            do
            {
                randomPos = (Vector2)player.position + Random.insideUnitCircle * spawnRadius;
                distance = Vector2.Distance(randomPos, player.position);
            }
            while (distance < minDistance);
            for(int i=0; i<=6; i++)
            {
                Instantiate(enemyPrefab, randomPos, Quaternion.identity);
                elapsedTime += spawnInterval;
                spawnInterval = 2f;

            } 
            
        }
    }
}
