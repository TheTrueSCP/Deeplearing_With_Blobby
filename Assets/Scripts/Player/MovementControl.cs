using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementControl : MonoBehaviour
{
    //Public Variables
    public Camera mainCamera;
    public float speed = 5;
    public float jumphigh = 20;
    public float crouchMultiplyer = 1;
    public bool changeDirection = false;
    public bool moveRight = false;
    public bool isGrounded = false;
    public float gravity = 40;


    //Private Variables
    private Rigidbody2D rigidbody2D;
    private GameVariables gameVariables;
    private GameObject spawn;
    private Vector3 jumpVec = Vector3.zero;
    private float currentGravity = 0f;

    void Start()
    {
        gameVariables = mainCamera.GetComponent<GameVariables>();
        rigidbody2D = GetComponent<Rigidbody2D>();
        spawn = GameObject.Find("Spawn");
    }

    private void FixedUpdate()
    {
        if (gameVariables.isGameRunning)
        {
            Vector3 finalVector = (Movement() * inverter() * crouchMultiplyer) + Vertical();
            rigidbody2D.velocity = finalVector * Time.fixedDeltaTime * 30;//Moving
        }
        
    }

    void Update()
    {
        resetJump();
        if (gameVariables.isGameRunning)
        {
            //rigidbody2D.transform.Rotate(0,getPlayerRot(),0);
            this.rigidbody2D.bodyType = RigidbodyType2D.Dynamic;
        }
        else
        {
            //this.transform.position =  spawn.transform.position;//Stop Game

            this.rigidbody2D.bodyType = RigidbodyType2D.Static;
        }


    }
    public void getPlayerRot()
    {
        if (Movement().x < 0)// If you Walk left(Value), 
        {
            if (transform.rotation.y == -1) // And you're look left, do nothing
            {
            }
            else if (transform.rotation.y == 0)// But, if you look right = 0, 
            {
                Vector3 RotationMouse1 = new Vector3(0, 180, 0);
                transform.Rotate(RotationMouse1);//Rotate the Player
            }

        }
        else if (Movement().x > 0)//If you Walk Right (Value),
        {

            if (transform.rotation.y == -1)// And you're looking left, 
            {
                Vector3 RotationMouse = new Vector3(0, -180, 0);
                transform.Rotate(RotationMouse);// Rotate the Player 
            }
            else if (transform.rotation.y == 0)// But, if you look right, do nothing
            {
            }
        }

    }

    //Movement
    public Vector3 Movement()
    {
        Vector3 moveVec = Vector3.zero;
        moveVec += Horizontal();
      //  moveVec += Vertical();
        return moveVec;
    }

    Vector3 Horizontal()
    {
        Vector3 horizontal = Vector3.zero;

        if (moveRight)
        {
            horizontal.x = speed;
        }
        else
        {
            horizontal.x = -speed;
        }

        return horizontal;
    }

    Vector3 Vertical()
    {
        Vector3 vector = Vector3.zero;
        vector += ApplyGravity();
        vector += jumpVec;


        return vector;
    }

    Vector3 ApplyGravity()
    {
        Vector3 gravityMovement = new Vector3(0, -currentGravity, 0);
        currentGravity += gravity * Time.fixedDeltaTime;

        if (isGrounded)
        {
            if (currentGravity > 1f)
            {
                currentGravity = 1f;
            }
        }

        return gravityMovement;
    }

    //Pathfinding
    public void moveTo(string tag)
    {
        Collider2D[] collider2D = Physics2D.OverlapCircleAll(this.transform.position, 100);//Get all Colliders in a specific radius
        Collider2D[] filteredObjects;
        Collider2D nearestTagObject;
        int countFilter = 0;
        int writeCount = -1;


        for (int i = 0; i < collider2D.Length - 1; i++)
        {
            if (collider2D[i].gameObject.CompareTag(tag))
            {
                countFilter++;//Add a count to instanciate the filtered objects array
            }
        }

        filteredObjects = new Collider2D[countFilter];

        for (int i = 0; i < collider2D.Length - 1; i++)
        {
            if (collider2D[i].gameObject.CompareTag(tag))
            {
                writeCount++;
                filteredObjects[writeCount] = collider2D[i];//Extract the right objects into a fresh array
            }

        }

        if (filteredObjects.Length > 0)
        {
            nearestTagObject = filteredObjects[0];
            for (int i = 0; i <= filteredObjects.Length - 1; i++)
            {
                if (calculateDistance(nearestTagObject.transform.position.x, filteredObjects[i].gameObject.transform.position.x, this.transform.position.x))//calculate which object is the nearest
                {
                    nearestTagObject = filteredObjects[i];

                }
            }

            nearestTagObject = filteredObjects[0];

            for (int i = 0; i < filteredObjects.Length; i++)
            {
                float difference = calculateDifference(this.transform.position.x, nearestTagObject.transform.position.x);

                Debug.Log(nearestTagObject.name);
         
                if (difference < 0)//Calcuclate in which direction the character should move
                {
                    moveRight = false;
                }
                else if (difference > 0 )
                {
                    moveRight = true;
                }
            }
        }
    }
    private float calculateDifference(float playerXPos, float nearestTagetXPos)
    {
        float playerXPosVal = playerXPos;
        float nearestTagetXPosVal = nearestTagetXPos;

        if (playerXPos < 0)
        {
            playerXPosVal = playerXPos * -1;
        }
        if (nearestTagetXPos < 0)
        {
            nearestTagetXPosVal = nearestTagetXPos * -1;
        }

        return playerXPosVal - nearestTagetXPosVal;

    }

    public bool calculateDistance(float nearestXPos, float filteredXPos, float xPosPlayer)
    {
        float nearestXPosVal = nearestXPos;
        float filteredXPosVal = filteredXPos;
        float xPosPlayerVal = xPosPlayer;

        float nearestXPosDifferenceToPlayer;
        float filteredXPosDifferenceToPlayer; 

        if (nearestXPos < 0)
        {
            nearestXPosVal = nearestXPos * -1;
        }
        if (filteredXPos < 0)
        {
            filteredXPosVal = filteredXPos * -1;
        }
        if(xPosPlayer < 0)
        {
            xPosPlayerVal = xPosPlayer * -1;
        }

        nearestXPosDifferenceToPlayer = xPosPlayerVal - nearestXPosVal;
        filteredXPosDifferenceToPlayer = xPosPlayerVal - filteredXPosVal;

        return nearestXPosDifferenceToPlayer > filteredXPosDifferenceToPlayer;
    }

    //Actions
    public void Jump()
    {
        
        jumpVec += new Vector3(0, jumphigh, 0);
    }

    public void resetJump()
    {
        if (jumpVec.y > 0)
        {
            jumpVec -= new Vector3(0, 4.5f, 0) * Time.deltaTime;
        }
        else if (jumpVec.y < 0)
        {
            jumpVec.y = 0;
        }


    }


    public void Sneak()
    {
        if (crouchMultiplyer < 1)
        {
            crouchMultiplyer = 1f;
        }
        else
        {
            crouchMultiplyer = 0.3f;
        }
    }

    public int inverter()
    {
        return changeDirection ? -1 : 1;
    }

    public void ChangeDirection()
    {
        changeDirection = !changeDirection;
    }

    //isGrounded values
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Ground"))
        this.isGrounded = true;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Ground"))
        this.isGrounded = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            this.isGrounded = false;
    }

}
