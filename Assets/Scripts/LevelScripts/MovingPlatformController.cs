using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPlatformController : MonoBehaviour
{
    public bool on;
    public Animator animator;
    public float time;
    private Rigidbody2D rigidBody2D;
    // Start is called before the first frame update
    void Start()
    {
        time = Time.time;
        animator = GetComponentInChildren<Animator>();
        rigidBody2D = GetComponent<Rigidbody2D>();
        on = true;
        animator.SetBool("on", true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
