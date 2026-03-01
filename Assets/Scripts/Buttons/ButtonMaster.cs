using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonMaster : MonoBehaviour
{
    public Camera mainCamera;

    private GameVariables gameVariables;
    private GameObject[] buttons;
    void Start()
    {
        buttons = GameObject.FindGameObjectsWithTag("moveButtons");
        gameVariables = mainCamera.GetComponent<GameVariables>();
    }

    // Update is called once per frame
    void Update()
    {
        if (gameVariables.isGameRunning)//De- activates the programming-buttons and controlbuttons when game is running
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                if (buttons[i].name == "Stop")
                {
                    buttons[i].SetActive(true);
                }
                else
                {
                    buttons[i].SetActive(false);
                }
            }
        }
        else
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                if (buttons[i].name == "Stop")
                {
                    buttons[i].SetActive(false);
                }
                else
                {
                    buttons[i].SetActive(true);
                }
            }
        }
    }
}
