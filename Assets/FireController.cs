using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireController : MonoBehaviour
{
    public bool on;
    public Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        on = false;
        animator = GetComponent<Animator>();
        animator.SetBool("on", false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        var player = collision.gameObject;
        if (player != null && player.tag.Equals("Player"))
        {
            on = true;
            animator.SetBool("on", true);
        }
    }
}
