using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class RespawnPointController : MonoBehaviour
{
    public Vector3 currentRespawnPoint;
    public Transform player;
    public int indexOfRespawnPoint = -1;
    // Start is called before the first frame update
    void Start()
    {
        currentRespawnPoint = new Vector3(-7.5f, -1.5f, 0f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ChangeRespawnPoint(int newIndex, Vector3 pointPosition)
    {
        if (newIndex > indexOfRespawnPoint)
        {
            indexOfRespawnPoint = newIndex;
            currentRespawnPoint = pointPosition;
        }
    }
}
