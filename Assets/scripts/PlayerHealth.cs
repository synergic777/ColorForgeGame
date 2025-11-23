using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public TMP_Text HPText;
    public float maxHealth = 100f;
    public float currentHealth;
    public GameObject deathParticles; // przeciwnik prefab particle system

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
    }
    public void TakeDamage(int dmg)
{
    currentHealth -= dmg;
    currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
    Debug.Log("Gracz otrzymał " + dmg + " dmg. HP: " + currentHealth);
    HPText.text = currentHealth + "/"  + maxHealth;
    if (currentHealth <= 0)
    {
       Die();
    }
}
    
    
        public void Die()
        {
            // instantiujemy particle system w miejscu wroga
            if (deathParticles != null)
            {
                GameObject particles = Instantiate(deathParticles, transform.position, Quaternion.identity);
                Destroy(particles, 2f); // automatycznie usuwamy po 2 sekundach
            }

            // niszczymy obiekt wroga
            Destroy(gameObject);
        }
}
