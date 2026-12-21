using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Scitftest : MonoBehaviour
{
    // Start is called before the first frame update
    public event Action Attack;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        this.InputQ();
    }
    protected void InputQ()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Debug.Log("Q");
            this.Attack?.Invoke();
        }
    }
}
