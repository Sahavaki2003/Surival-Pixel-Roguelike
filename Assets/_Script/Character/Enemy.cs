using System;
using UnityEngine;

public class Enemy : AbsCharacter, IDamageable, ITeamMember
{
    [Header("Health")]
    [SerializeField] private float initialHp = 100f;
    public TeamType Team => TeamType.Enemy;
    
    [Header("Attack Settings")]
    [SerializeField] private HealthBar healthBar;
    [SerializeField] private GameObject FirePoint;
    [SerializeField] private GameObject DieEffect;
    [SerializeField] private Transform Target;
    [SerializeField] private float actionDistance = 2f;
    [SerializeField] private EnemyAnimation enemyAnimation;
    public static event Action<Enemy> EnemyDie;
    private bool isAttacking;
    private bool isDead;

    private void Awake()
    {
        Hp = initialHp;
    }

    private void OnEnable()
    {
        GameObject playerObj = GameObject.Find("Player");

        if (playerObj != null)
        {
            Target = playerObj.transform;
        }
    }

    private void Start()
    {
        if (FirePoint != null)
        {
            FirePoint.SetActive(false);
        }
    }

    private void Update()
    {
        if (Target == null || isDead) return;

        GetDistance();
    }

    //tính toán khoảng cách để enemy tấn công player
    private void GetDistance()
    {
        float distance = Vector2.Distance(transform.position,Target.position);

        bool shouldAttack = distance <= actionDistance;

        // Chỉ xử lý khi trạng thái thay đổi
        if (shouldAttack == isAttacking) return;

        isAttacking = shouldAttack;

        if (isAttacking)
        {
            Attack();
        }
        else
        {
            NoAttack();
        }
    }

    protected override void Attack()// tấn công
    {
        if (FirePoint != null)
            FirePoint.SetActive(true);

        Debug.Log("Enemy đang tấn công");
    }

    protected override void NoAttack()// không tấn công
    {
        if (FirePoint != null)
            FirePoint.SetActive(false);

        Debug.Log("Enemy đang di chuyển đến Player");
    }

    public void TakeDamage(float damage)
    {
        if (isDead)return;

        Hp -= damage;
        Hp = Mathf.Clamp(Hp, 0f, initialHp);

        Debug.Log("Player HP: " + Hp);

        // Cập nhật thanh máu
        if (healthBar != null)
        {
            healthBar.UpdateHealthBar(Hp, initialHp);
        }
        else
        {
            Debug.LogError("Chưa gán HealthBar trong Inspector!");
        }
        if (Hp <= 0)
        {
            Hp = 0;
            this.OnDie();
        }
    }

    protected override void OnDie()
    {
        if (isDead) return;
        EnemyDie?.Invoke(this);
        Debug.Log("enemy đã chết");
        enemyAnimation.Die();

        isDead = true;

        if (FirePoint != null)
        FirePoint.SetActive(false);

        EnemyWaveMember waveMember = GetComponent<EnemyWaveMember>();

        if (waveMember != null)
        {
            waveMember.ReportDeath();
        }

        GameObject EnemyEffect = Instantiate(DieEffect, transform.position, Quaternion.identity);

        // Phát tất cả Particle System kể cả object con
        ParticleSystem[] particles = EnemyEffect.GetComponentsInChildren<ParticleSystem>();

        foreach (ParticleSystem ps in particles)
        {
            ps.Play();
        }

        Destroy(this.gameObject, 1f);
    }
}
