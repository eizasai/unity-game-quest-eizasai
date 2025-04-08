using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FanController : MonoBehaviour
{
    public bool on;
    public Animator animator;
    public float time;
    // Start is called before the first frame update
    void Start()
    {
        time = Time.time;
        animator = GetComponentInChildren<Animator>();
        on = true;
        animator.SetBool("on", true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TurnFanOff()
    {
        on = false;
        animator.SetBool("on", false);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        var player = other.gameObject.GetComponent<PlayerRespawn>();
        if (player != null && Time.time - time > 0.2f)
        {
            player.GetComponent<PlayerController>().LiftPlayer();
            time = Time.time;
        }
    }
}
