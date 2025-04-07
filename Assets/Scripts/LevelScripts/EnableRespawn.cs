using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnableRespawn : MonoBehaviour
{
    public Transform respawnController; 
    public bool activated = false;
    public Animator animator;
    public Vector2 checkpointPosition; 
    public int index;
    // Start is called before the first frame update
    void Start()
    {
        checkpointPosition = GetComponent<Transform>().position;
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        var player = collision.gameObject.GetComponent<PlayerController>();
        if (player != null)
        {
            activated = true;
            animator.SetBool("activated", true);
            respawnController.GetComponent<RespawnPointController>().ChangeRespawnPoint(index, checkpointPosition);
        }
    }
}
