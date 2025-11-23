using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public int damage = 3;
    public int Enemyhp = 5;
    int i = 0;
    public GameObject thisgameObject;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth hp = other.GetComponent<PlayerHealth>();
            if (hp != null)
            {
                hp.TakeDamage(damage);
            }
        }else if (other.CompareTag("bullet"))
        {
            Enemyhp = Enemyhp - damage;
            Debug.Log("Zadano damage. HP: " + Enemyhp);

            if (Enemyhp <= 0)
            {
                Destroy(thisgameObject);
            }

        }
    }
}
