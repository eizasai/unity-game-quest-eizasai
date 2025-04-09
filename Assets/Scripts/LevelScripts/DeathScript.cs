using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathScript : MonoBehaviour
{
    private Transform player;
    // Start is called before the first frame update
    void Start()
    {
        GameObject plr = GameObject.FindWithTag("Player");
        player = plr.transform;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        var player = collision.gameObject.GetComponent<PlayerRespawn>();
        if (player != null)
        {
            Invoke("RespawnPlayer", 0.1f);
        }
    }

    void OnTriggerEnter2D(Collider2D collision) 
    {
        var player = collision.gameObject.GetComponent<PlayerRespawn>();
        if (player != null)
        {
            Invoke("RespawnPlayer", 0.1f);
        }
    }
    void RespawnPlayer()
    {
        player.GetComponent<PlayerRespawn>().Respawn();
    }
}
