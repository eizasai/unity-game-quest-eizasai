using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SawController : MonoBehaviour
{
    public bool on;
    public Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        on = true;
        animator.SetBool("on", true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TurnSawOn()
    {
        on = true;
        animator.SetBool("on", true);
    }
    public void TurnSawOff()
    {
        on = false;
        animator.SetBool("on", false);
    }
}
