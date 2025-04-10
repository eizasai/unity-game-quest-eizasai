using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class WinZone : MonoBehaviour
{
    public TextMeshProUGUI textMeshProUGUI;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        textMeshProUGUI.text = "You Win!";
    }
}
