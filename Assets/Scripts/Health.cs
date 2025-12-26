using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{
    [SerializeField] private float health = 100f;

    private float maxHealth;

    void Awake()
    {
        maxHealth = health;
    }



    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0)
        {
            if (gameObject.tag != "Player") Debug.Log("Убит тип " + gameObject.name);
            else SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public float GetHealth() => health;
    public float GetMaxHealth() => maxHealth;
}
