using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scriptfattack : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private Scitftest _scitftest;
    [SerializeField] private Animator _animator;

    void OnEnable()
    {
        _scitftest.Attack += Attack;
    }
    // Update is called once per frame
    void OnDisable()
    {
        _scitftest.Attack -= Attack;
    }
    protected void Attack()
    {
        if (_animator != null)
        {
            _animator.SetTrigger("attack");
        }
    }
}
