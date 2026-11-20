
using System.IO;
using UnityEngine;
using UnityEngine.AI;
using System;

public class NavMeshEnemy : MonoBehaviour
{
    [SerializeField]private Transform Target;
    [SerializeField]private NavMeshAgent agent;
    [SerializeField]private float actionDistance = 2f;
    [SerializeField] private EnemyAnimation enemyAnimation;
    private bool isDead;
    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updatePosition = true;
        agent.updateRotation = false;
        agent.updateUpAxis = false;
    }
    void OnEnable()
    {
        Enemy.EnemyDie += OnEnemyDie;
        GameObject playerObj = GameObject.Find("Player");
        if (playerObj != null)
        {
            Target = playerObj.transform;
        }
    }
    void OnDisable()
    {
        Enemy.EnemyDie -= OnEnemyDie;
    }
    void Update()
    {
        if (isDead) return;
        this.GetDistance();
    }

    //tính toán khoảng cách giữ player và enemy, nếu mà <= vào actionDistance thì dừng lại >= thì đi tiếp
    private void GetDistance()
    {
        if(Target == null) return;
        float distance = Vector3.Distance(transform.position,Target.position);

        if(distance <= actionDistance)
        {
            agent.updatePosition = false;
            agent.SetDestination(transform.position);
            enemyAnimation.SetRunning(false);
        }
        else if(distance > actionDistance)
        {
            enemyAnimation.SetRunning(true);
            agent.updatePosition = true;
            agent.SetDestination(Target.position);
        }
    }
    private void OnEnemyDie(Enemy deadEnemy)
    {
        if (deadEnemy != GetComponent<Enemy>()) return;

        isDead = true;
        agent.isStopped = true;
        agent.ResetPath();

        enemyAnimation.SetRunning(false);
    }
}
