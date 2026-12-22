using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeDestroyBullet : MonoBehaviour
{
    [SerializeField] private float destroyTime = 2f;
    void Start()
    {
        Destroy(this.gameObject, destroyTime);
    }
}
