using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rigidBody;

    public float speed = 5.0f;
    public float jumpForce = 4.0f;
    public float airControlForce = 10.0f;
    public float airControlMax = 1.5f;
    public bool grounded;
    public bool R;
    public bool B;
    public bool G;


    // Use this for initialization
    void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
    }

    void FixedUpdate()
    {
        
        float h = Input.GetAxis("Horizontal");

        // Check if we are on the ground
        if (grounded)
        {
            if (Input.GetAxis("Jump") > 0.0f)
            {
                rigidBody.AddForce(
                    new Vector2(0.0f, jumpForce),
                    ForceMode2D.Impulse
                );
            }
            
            else
            {
                rigidBody.linearVelocity = new Vector2(
                    speed * h,
                    rigidBody.linearVelocityY
                );
                
            }
            
        }
        //when R is pressed it sets R to true and the others too false
        if (Input.GetKeyUp(KeyCode.R))
        {
            R = true;
            B = false;
            G = false;
        }
        //when B is pressed it sets b to true and the others too false
         if (Input.GetKeyUp(KeyCode.B))
        {
            B = true;
            R = false;
            G = false;
        }
        //when G is pressed it sets G to true and the others too false
         if (Input.GetKeyUp(KeyCode.G))
        {
            G = true;
            B = false;
            R = false;
        }

        if(R == true)
        {
     
            if (collision.gameObject.layer == 6)
                {   
                    GetComponent<BoxCollider2D>().enabled = false;
                }
    

        }





    }

        
    
    private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.layer == 3)
            {
                grounded = true;
            }
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            if (collision.gameObject.layer == 3)
            {
                grounded = false;
            }
        }
}