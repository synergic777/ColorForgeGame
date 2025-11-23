
    using UnityEngine;

public class EnemyAI: MonoBehaviour
{
    public float speed = 3f;
    private Transform player;

    void Start()
    {
        // znajdź gracza po tagu
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if(player == null) return;

        // oblicz kierunek do gracza
        Vector2 direction = (player.position - transform.position).normalized;

        // poruszaj się
        transform.position += (Vector3)direction * speed * Time.deltaTime;
    }
}

