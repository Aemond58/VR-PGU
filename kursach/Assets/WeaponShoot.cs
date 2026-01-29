using UnityEngine;

public class WeaponShoot : MonoBehaviour
{
    public GameObject bulletPrefab;   // префаб пули
    public Transform firePoint;        // точка выстрела
    public float fireRate = 0.15f;     // скорострельность

    private float nextFireTime;

    void Update()
    {
        // если зажата ЛКМ и прошло достаточно времени
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }
}
