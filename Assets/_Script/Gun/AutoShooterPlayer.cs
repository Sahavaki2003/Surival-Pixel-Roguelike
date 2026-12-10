
using UnityEngine;

public class AutoShooterPlayer : AbsAutoShooter
{
    [SerializeField] private Transform target;
    [SerializeField] private float fireRatePlayer = 1f;
    [SerializeField] private float bulletSpeedPlayer = 7f;
    [SerializeField] private float shootDistance = 3f;

    void Awake()
    {
        fireRate = fireRatePlayer;
        bulletSpeed = bulletSpeedPlayer;
    }

    void Update()
    {
        IntanceGameobj();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
    }

    private void IntanceGameobj()
    {
        Enemy[] enemies = FindObjectsOfType<Enemy>();

        float closestDistance = Mathf.Infinity;
        target = null;

        foreach (Enemy enemy in enemies)
        {
            if (enemy == null) continue;

            float distance = Vector2.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                target = enemy.transform;
            }
        }
    }

    protected override GameObject SpawnBullet()
    {
        // Không có mục tiêu thì không bắn
        if (target == null) return null;

        // Kiểm tra khoảng cách
        float distance = Vector2.Distance(
            transform.position,
            target.position
        );

        if (distance > shootDistance) return null;

        GameObject bullet = base.SpawnBullet();

        if (bullet == null) return null;

        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();

        if (bulletRb != null)
        {
            Vector2 direction =
                (target.position - firePoint.position).normalized;

            bulletRb.velocity = direction * bulletSpeed;
        }

        return bullet;
    }
}
