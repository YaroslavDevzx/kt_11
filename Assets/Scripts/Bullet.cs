using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] private float moveSpeed = 10;
    [SerializeField] private float Damage = 25;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (PlayerMove.Instance.isFacingRight) rb.AddForce(Vector2.right * moveSpeed);
        else rb.AddForce(Vector2.left * moveSpeed);

        Destroy(gameObject, 5);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        
        Health health = collision.gameObject.GetComponent<Health>();
        if (health) health.TakeDamage(Damage);
        Destroy(gameObject);
    }
}
