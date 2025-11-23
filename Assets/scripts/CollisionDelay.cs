using UnityEngine;

public class CollisionDelay : MonoBehaviour
{
    // Czas, przez jaki kolizja ma być ignorowana
    public float ignoreDuration = 0.5f; 

    private Collider2D objectCollider;

    void Start()
    {
        // Pobierz Collider2D tego obiektu
        objectCollider = GetComponent<Collider2D>();
        
        // Jeśli nie ma Collider2D, zakończ
        if (objectCollider == null)
        {
            Debug.LogError("Collider2D missing on the placed object.");
            return;
        }

        // Znajdź obiekt gracza na scenie
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            Collider2D playerCollider = player.GetComponent<Collider2D>();
            
            if (playerCollider != null)
            {
                // **Wyłącz kolizję** między tym obiektem a graczem
                Physics2D.IgnoreCollision(objectCollider, playerCollider, true);
                
                // Włącz kolizję z powrotem po określonym czasie
                Invoke("EnableCollision", ignoreDuration);
            }
            else
            {
                Debug.LogWarning("Player object does not have a Collider2D component.");
            }
        }
        else
        {
            Debug.LogWarning("Player object with tag 'Player' not found.");
        }
    }

    void EnableCollision()
    {
        // Znajdź obiekt gracza ponownie
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Collider2D playerCollider = player.GetComponent<Collider2D>();
            if (playerCollider != null)
            {
                // **Włącz kolizję** z powrotem
                Physics2D.IgnoreCollision(objectCollider, playerCollider, false);
                Debug.Log("Collision re-enabled with Player.");
            }
        }
    }
}