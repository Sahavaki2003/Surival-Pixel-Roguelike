
using UnityEngine;

public class AutoShooterPlayer : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform  FirePoint;
    [SerializeField] private float bulletSpeed = 7f;
    [SerializeField] private GameObject fireEffect;
    //[SerializeField] private float bulletForce = 0.5f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            this.FireBullet();
        }
    }

private void FireBullet()
{
    GameObject bullet = Instantiate(bulletPrefab,FirePoint.position,Quaternion.identity);

    // Tạo hiệu ứng bắn
    GameObject effect = Instantiate(fireEffect,FirePoint.position,Quaternion.identity);

    // Phát tất cả Particle System kể cả object con
    ParticleSystem[] particles = effect.GetComponentsInChildren<ParticleSystem>();

    foreach (ParticleSystem ps in particles)
    {
        ps.Play();
    }

    Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
    rb.AddForce(transform.right * bulletSpeed, ForceMode2D.Impulse);
}

}
