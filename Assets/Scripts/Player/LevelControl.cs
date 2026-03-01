using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelControl : MonoBehaviour
{
    public Canvas canvas;
    private MovementControl movementControl;
    private GameObject[] canvasChildren;
    private GameObject winScreen;
    private GameObject LooseScreen;

    void Start()
    {
        for (int i = 0; i < canvasChildren.Length; i++)
        {
            if(canvasChildren[i].name == "WinScreen")
            {
                winScreen = canvasChildren[i];
            }
            else if (canvasChildren[i].name == "LooseScreen")
            {
                LooseScreen = canvasChildren[i];
            }
        }

        movementControl = GetComponent<MovementControl>();
    }

    // Update is called once per frame
    void Update()
    {
     
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("exit"))
        {
              
        }
    }
}
