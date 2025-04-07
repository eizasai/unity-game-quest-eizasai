using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _velocity_x = 5f;
    [SerializeField] private float _velocity_y = 10f;
    private Rigidbody2D _rb;
    public Collider2D collider2d;
    public SpriteRenderer spriteRenderer;
    public Animator animator;
    public bool isGrounded;
    Vector2 move;
    float vx;
    float vy;

    // Start is called before the first frame update
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        collider2d = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        vx = Input.GetAxis("Horizontal");
        if (vx > 0.01f) 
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
        else 
        {
            animator.SetBool("running", false);
            move.x = 0;
        }
        vy = Input.GetAxis("Vertical");
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            _rb.AddForce(new Vector2(0f, _velocity_y));
            isGrounded = false;
        }
        else
        {
            move.y = _rb.velocity[1];
        }
        _rb.velocity = move;
    }   

    void OnCollisionEnter2D()
    {
        isGrounded = true;
    }
}
