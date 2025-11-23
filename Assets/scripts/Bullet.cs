using UnityEngine;

public class Bullet : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Sprawdza kolizję z enemy
        if (other.CompareTag("enemy"))
        {
            Destroy(gameObject); // niszczy pocisk
        }

        
        else if (other.CompareTag("obstacle"))
        {
            Destroy(gameObject);
        }
    }
}
