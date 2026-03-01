using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Programming : MonoBehaviour
{
    public int[] path;//1 Walk left; 2 Walk Right; 3 Jump; 4 Crouch
    private int lastPiece = 0;
    private int readCount = 0;
    private MovementControl movementControl;
    void Start()
    {
        path = new int[100];
        movementControl = GetComponent<MovementControl>();
    }

    // Update is called once per frame
    void Update()
    {
        if (readCount == 0 && path[1] > 0)//Initial Start
        {
            calculateNextStep();
        }
    }

    public void calculateNextStep()
    {

        int action = path[readCount += 1];//Read which movement was programmed
        switch (action)
        {
            case 1:
            
                break;

            case 2:
            
                break;

            case 3:
                movementControl.Jump();
                break;

            case 4:
                movementControl.Sneak();
                break;

        }

    }


    public void writePathpiece(int piece)
    {
        if (lastPiece < 99)
        {
            path[lastPiece += 1] = piece;
        }
    }

    public void clear()
    {
        lastPiece = 0;
        readCount = 0;//resets everything
        path = new int[100];
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("actionTrigger"))
        {
            calculateNextStep();//Wehn colliding with checkpoint, read next step
        }
    }
}
