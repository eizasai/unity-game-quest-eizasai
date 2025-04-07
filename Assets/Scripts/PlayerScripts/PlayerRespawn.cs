using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public Transform RespawnPoints; // Assign in Inspector or set on start
    public RespawnPointController respawnPointController;
    private Rigidbody2D rb;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        respawnPointController = RespawnPoints.GetComponent<RespawnPointController>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Respawn()
    {
        rb.velocity = Vector2.zero;
        transform.position = respawnPointController.currentRespawnPoint;
    }
}
