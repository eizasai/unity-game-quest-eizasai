using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPlatformController : MonoBehaviour
{
    public bool on;
    public Animator animator;
    public float time;
    private Rigidbody2D rigidBody2D;
    public float move_time;
    public float speed;
    public Vector2 direction;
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
        if (Time.time - time > move_time)
        {
            time = Time.time;
            direction = InvertVector(direction);
        }
        rigidBody2D.velocity = speed * direction;
    }

    private Vector2 InvertVector(Vector2 vector3) {
        return new Vector2(-vector3[0], -vector3[1]);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        var player = collision.gameObject;
        if (player != null && player.tag.Equals("Player"))
        {
            if (player.transform.position[1] - transform.position[1] > 1.6 && !player.GetComponent<PlayerController>().playerJumped) 
            {
                player.transform.GetComponent<PlayerController>().playerOnPlatform = true;
                player.transform.SetParent(transform);
            }
        }
    }
    void OnCollisionExit2D(Collision2D other)
    {
        var player = other.gameObject;
        if (player != null && player.tag.Equals("Player"))
        {
            player.transform.GetComponent<PlayerController>().playerOnPlatform = false;
            player.transform.SetParent(null);
        }
    }
}
