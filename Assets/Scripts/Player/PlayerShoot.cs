using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    [SerializeField] private Transform bulletTransform;
    [SerializeField] private GameObject bulletPrefab;
    void Update()
    {
        HandleShoot();
    }
    void HandleShoot()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0)) Instantiate(bulletPrefab, bulletTransform.position, Quaternion.identity);
    }
}
