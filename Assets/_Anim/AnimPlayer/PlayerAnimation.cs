using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private static readonly int IsRunningHash = Animator.StringToHash("IsRunning");

    public void SetRunning(bool isRunning)
    {
        animator.SetBool(IsRunningHash, isRunning);
    }

    public void PlayAttack()
    {
        //animator.SetTrigger("Attack");
    }

    public void PlayDie()
    {
        //animator.SetTrigger("Die");
    }
}