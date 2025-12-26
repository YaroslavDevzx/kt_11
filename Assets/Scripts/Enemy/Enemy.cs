using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float Damage = 10;

    private Health enemyHealth;

    void Awake()
    {
        enemyHealth = GetComponent<Health>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (enemyHealth.GetHealth() <= 0f) return;

        Health playerHealth = collision.gameObject.GetComponent<Health>();
        if (playerHealth) playerHealth.TakeDamage(Damage);
    }
}
