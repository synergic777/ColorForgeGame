using UnityEngine;

public class AutoShooter : MonoBehaviour
{
    public float range = 5f;
    public float fireRate = 0.5f;
    public GameObject bulletPrefab;
    public Transform firePoint;

    private float fireTimer = 0f;

    void Update()
    {
        fireTimer -= Time.deltaTime;

        // znajdź najbliższego wroga
        GameObject nearestEnemy = FindNearestEnemy();

        if (nearestEnemy != null)
        {
            
            float distance = Vector3.Distance(transform.position, nearestEnemy.transform.position);

            if (distance <= range && fireTimer <= 0f)
            {
                Shoot(nearestEnemy.transform);
                fireTimer = fireRate;
            }
        }
    }

    GameObject FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("enemy");

        GameObject nearest = null;
        float minDist = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            float dist = Vector3.Distance(transform.position, enemy.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = enemy;
            }
        }

        return nearest;
    }

    void Shoot(Transform target)
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

        // nadaj kulce kierunek
        Vector3 direction = (target.position - firePoint.position).normalized;

        bullet.GetComponent<Rigidbody2D>().linearVelocity = direction * 7f; // zmień prędkość jak chcesz
    }
}
