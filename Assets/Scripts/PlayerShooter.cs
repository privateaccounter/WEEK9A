using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    public ObjectPool poolManager;
    public Transform firePoint;
    public string projectilePoolName = "Projectiles";

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        GameObject projectile = poolManager.GetObjectFromPool(projectilePoolName);

        projectile.transform.position = firePoint.position;
        projectile.transform.rotation = firePoint.rotation;
    }
}