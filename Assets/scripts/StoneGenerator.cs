using UnityEngine;

public class StoneGenerator : MonoBehaviour
{
    // Czas między kolejnymi próbami generowania kamienia (8 sekund)
    public float timeBetweenSpawns = 8.0f; 
    // Prefab kamienia, który ma być generowany
    public GameObject stonePrefab;
    // Maksymalny obszar, w którym kamienie mogą być generowane
    public Vector2 spawnAreaSize = new Vector2(30f, 20f);
    // Offset od środka, jeśli generator nie jest na (0,0,0)
    public Vector3 spawnOffset = Vector3.zero;

    private float nextSpawnTime;

    void Start()
    {
        // Ustawienie czasu pierwszej próby generowania
        nextSpawnTime = Time.time + timeBetweenSpawns;
    }

    void Update()
    {
        // Sprawdzanie, czy nadszedł czas na próbę generowania nowego kamienia
        if (Time.time >= nextSpawnTime)
        {
            TrySpawnStone();
            // Ustawienie czasu następnej próby generowania
            nextSpawnTime = Time.time + timeBetweenSpawns;
        }
    }

    void TrySpawnStone()
    {
        if (stonePrefab == null)
        {
            Debug.LogError("Stone Prefab is not assigned in the StoneGenerator.");
            return;
        }

        // Losowanie pozycji w obszarze
        float randomX = Random.Range(-spawnAreaSize.x / 2f, spawnAreaSize.x / 2f);
        float randomY = Random.Range(-spawnAreaSize.y / 2f, spawnAreaSize.y / 2f);

        Vector3 spawnPosition = new Vector3(randomX, randomY, 0f) + spawnOffset;

        // Opcjonalnie: Można dodać dodatkowy, rzadszy warunek
        // na przykład, aby kamienie pojawiały się tylko co którąś próbę
        // Ale zgodnie z Twoim zapytaniem ("every 8 seconds"), generujemy co 8s.

        // Sprawdzamy, czy w danym miejscu nie ma już innego bloku (opcjonalnie)
        // Dla uproszczenia, na razie spawnujemy, gdziekolwiek.
        
        Instantiate(stonePrefab, spawnPosition, Quaternion.identity);
        Debug.Log("Stone spawned at " + spawnPosition);
    }

    // Opcjonalnie: Rysowanie obszaru generowania w edytorze
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position + spawnOffset, new Vector3(spawnAreaSize.x, spawnAreaSize.y, 0));
    }
}