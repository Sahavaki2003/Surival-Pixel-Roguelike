using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAnimation : MonoBehaviour
{
    [SerializeField] private Animator animator;
    private static readonly int IsRunningHash = Animator.StringToHash("IsRunning");
    private static readonly int IsDieHash = Animator.StringToHash("IsDie");
    
    public void SetRunning(bool isRunning)
    {
        animator.SetBool(IsRunningHash, isRunning);
    }
    public void Die()
    {
        animator.SetBool(IsDieHash, true);
    }
}
