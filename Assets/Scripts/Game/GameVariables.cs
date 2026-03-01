using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameVariables : MonoBehaviour
{
    public bool isGameRunning = false;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void startGame()
    {
        isGameRunning = true;
    }

    public void stopGame()
    {
        isGameRunning = false;
    }
}
