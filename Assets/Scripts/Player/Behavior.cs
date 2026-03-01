using UnityEngine;

public class Behavior : MonoBehaviour
{
    private MovementControl movementControl;
    private BoxCollider2D boxCollider2D;
    private Animator animator;

    public int[] movementData = new int[5];//1pathfinding; 2jump ; 3crouch 
    public int[] enviromentData = new int[5];// 1Spikes; 2Hole; 3shaft ;4Door

    void Start()
    {
      boxCollider2D = GetComponent<BoxCollider2D>();
      movementControl = GetComponent<MovementControl>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < movementData.Length; i++)
        {
            if(movementData[i] == 1)
            {
                movementControl.moveTo(translateNumberToTag(enviromentData[i]));
            }
        }
        
        if (movementControl.crouchMultiplyer != 1)
        {
            boxCollider2D.offset = new Vector2(boxCollider2D.offset.x, -0.02f);
            boxCollider2D.size = new Vector2(boxCollider2D.size.x, 0.14f);
        }
        else
        {
            boxCollider2D.offset = new Vector2(boxCollider2D.offset.x, 0);
            boxCollider2D.size = new Vector2(boxCollider2D.size.x, 0.16f);
        }
    }

    private string translateNumberToTag(int number)
    {
        switch(number)
        {
            case 1:
                return "spike";
                break;
            case 2:
                return "hole";
                break;
            case 3:
                return "shaft";
                break;
            case 4:
                return "door";
                break;

               

        }
        return string.Empty;
    }


    private void spikes(int behavior, int spot)//1walk; 2jump ; 3crouch ; changeDirection
    {
        movementData[spot] = behavior;
        enviromentData[spot] = 1;
    }
    private void hole(int behavior, int spot)//1walk; 2jump ; 3crouch; changeDirection
    {
        movementData[spot] = behavior;
       enviromentData[spot] = 2;
    }
    private void shaft(int behavior, int spot)//1walk; 2jump ; 3crouch ; changeDirection
    {
        movementData[spot] = behavior;
        enviromentData[spot] = 3;
    }
    private void door(int behavior, int spot)//1walk; 2jump ; 3crouch ; changeDirection
    {
        movementData[spot] = behavior;
        enviromentData[spot] = 4;
    }

        private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("spike"))
        {
            switch (getActionFromActionArray(getArrayDigitEnviromentBehavior(1)))
            {
                case 1:
                    movementControl.moveTo("spike");
                    break;

                case 2:
                    movementControl.Jump();
                    break;

                case 3:
                    movementControl.Sneak();
                    break;

                case 4:
                    movementControl.ChangeDirection();
                    break;

                default:
                    break;
            }

        }
        
    }

    private int getArrayDigitEnviromentBehavior(int enviromentNumber) // get ArrayDigit when enviroment behavior is present
    {

        for (int i = 0; i < enviromentData.Length; i++)
        {

            if (enviromentData[i] == enviromentNumber)
            {
                return i;
            }

            
        }
        return 0;

    }

    private int getActionFromActionArray(int arrayDigit)
    {
        if (arrayDigit == 0)
        {
            return 0;
        }

        return movementData[arrayDigit];

        
    
    
    }

}
