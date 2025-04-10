using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _velocity_x = 5f;
    [SerializeField] private float _velocity_y = 20f;
    private Rigidbody2D _rb;
    public Collider2D collider2d;
    public SpriteRenderer spriteRenderer;
    public Animator animator;
    public bool isGrounded;
    public bool playerOnPlatform;
    public bool playerPushed;
    public bool playerJumped;
    public AudioClip landingAudio;
    public AudioClip jumpingAudio;
    Vector2 move;
    float vx;
    float vy;

    // Start is called before the first frame update
    void Start()
    {
        playerOnPlatform = false;
        playerJumped = false;
        isGrounded = true;
        _rb = GetComponent<Rigidbody2D>();
        collider2d = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        vy = Input.GetAxis("Vertical");
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            move.y = _velocity_y;
            animator.SetBool("jumping", true);
            playerJumped = true;
            isGrounded = false;
            AudioSource.PlayClipAtPoint(jumpingAudio, transform.position);
            if (playerOnPlatform)
            {
                playerOnPlatform = false;
                transform.SetParent(null);
            }
        }
        else if (Math.Abs(_rb.velocity.y) < 0.01f)
        {
            move.y = _rb.velocity.y;
            isGrounded = true;
            animator.SetBool("jumping", false);
        }
        else if (playerOnPlatform) {
            move.y = transform.parent.transform.GetComponent<Rigidbody2D>().velocity.y;
            animator.SetBool("jumping", false);
            isGrounded = true;
        }
        else if (Math.Abs(_rb.velocity.y) > 0.01f)
        {
            move.y = _rb.velocity.y;
            isGrounded = false;
            animator.SetBool("jumping", true);
        }
        else
        {
            move.y = _rb.velocity.y;
        }
        vx = Input.GetAxis("Horizontal");
        if (playerPushed)
        {
            move.x = _rb.velocity.x;
            animator.SetBool("running", false);
        }
        else if (vx > 0.01f) 
        {
            spriteRenderer.flipX = false;
            move.x = _velocity_x;
            animator.SetBool("running", true);          
        }
        else if (vx < -0.01f)
        {
            spriteRenderer.flipX = true;
            move.x = -_velocity_x;
            animator.SetBool("running", true);
        }
        else if (playerOnPlatform)
        {
            move.x = transform.parent.transform.GetComponent<Rigidbody2D>().velocity.x;
            animator.SetBool("running", false);
        }
        else 
        {
            move.x = 0f;
            animator.SetBool("running", false);
        }
        
        _rb.velocity = move;
    }   

    void OnCollisionEnter2D()
    {
        animator.SetBool("jumping", false);
        playerJumped = false;
        isGrounded = true;
        AudioSource.PlayClipAtPoint(landingAudio, transform.position);
    }

    public void PushPlayer(Vector2 velocity_change)
    {
        _rb.velocity = velocity_change;
    }
}
