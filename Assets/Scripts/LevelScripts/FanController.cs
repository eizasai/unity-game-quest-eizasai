using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class FanController : MonoBehaviour
{
    public bool on;
    public Animator animator;
    public float time;
    public Vector2 direction;
    public double angle;
    public float push_velocity = 15f;
    // Start is called before the first frame update
    void Start()
    {
        time = Time.time;
        animator = GetComponentInChildren<Animator>();
        on = true;
        animator.SetBool("on", true);
        angle = -transform.rotation.eulerAngles[2] * (Math.PI / 180f);
        direction = push_velocity * (new Vector2((float)Math.Sin(angle),  (float)Math.Cos(angle)));
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TurnFanOn()
    {
        on = true;
        animator.SetBool("on", true);
    }
    public void TurnFanOff()
    {
        on = false;
        animator.SetBool("on", false);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        var player = other.gameObject.GetComponent<PlayerController>();
        if (player != null && Time.time - time > 0.2f)
        {
            player.playerPushed = true;
            player.PushPlayer(direction);
            time = Time.time;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        var player = other.gameObject.GetComponent<PlayerController>();
        if (player != null)
        {
            player.playerPushed = false;
        }
    }
}
