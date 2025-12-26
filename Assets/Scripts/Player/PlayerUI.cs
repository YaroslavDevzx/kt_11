using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] private Slider healthSlider;

    private Health playerHealth;

    void Start()
    {

        playerHealth = GetComponent<Health>();
    }


    void Update()
    {
        healthSlider.value = playerHealth.GetHealth() / playerHealth.GetMaxHealth();
    }
}
