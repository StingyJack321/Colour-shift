using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rigidBody;
    SpriteRenderer spriteRenderer;

    public float speed = 5.0f;
    public float jumpForce = 4.0f;
    public float airControlForce = 10.0f;
    public float airControlMax = 1.5f;
    public bool grounded;
    public bool R;
    public bool B;
    public bool G;
    private int groundContacts;
    public bool NearDoor1;
    public bool NearDoor2;
    public bool NearDoor3;
    public bool NearDoor4;

    // Use this for initialization
    void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        // this will be my interact key
        if (NearDoor1 && Input.GetKeyUp(KeyCode.E))
        {
            SceneManager.LoadScene("Tutorial");
        }
        if (NearDoor2 && Input.GetKeyUp(KeyCode.E))
        {
            SceneManager.LoadScene("Map1");
        }
        if (NearDoor3 && Input.GetKeyUp(KeyCode.E))
        {
            SceneManager.LoadScene("Map2");
        }
         if (NearDoor4 && Input.GetKeyUp(KeyCode.E))
        {
            SceneManager.LoadScene("Door way");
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


        if (R)
        {
            Physics2D.IgnoreLayerCollision(gameObject.layer, 6, true);
            Physics2D.IgnoreLayerCollision(gameObject.layer, 7, false);
            Physics2D.IgnoreLayerCollision(gameObject.layer, 8, false);
            spriteRenderer.color = Color.red;
        }
        else if (B)
        {
            Physics2D.IgnoreLayerCollision(gameObject.layer, 6, false);
            Physics2D.IgnoreLayerCollision(gameObject.layer, 7, false);
            Physics2D.IgnoreLayerCollision(gameObject.layer, 8, true);
            spriteRenderer.color = Color.blue;
        }
        else if (G)
        {
            Physics2D.IgnoreLayerCollision(gameObject.layer, 6, false);
            Physics2D.IgnoreLayerCollision(gameObject.layer, 7, true);
            Physics2D.IgnoreLayerCollision(gameObject.layer, 8, false);
            spriteRenderer.color = Color.green;
        }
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

    




    }

        
    
        private bool IsGroundLayer(int layer)
    {
        return layer == 3 || layer == 6 || layer == 7 || layer == 8;
    }

    private void OnCollisionEnter2D(Collision2D collision )
    {
        if (IsGroundLayer(collision.gameObject.layer))
            groundContacts++;
        grounded = groundContacts > 0;
        
        
        
        
    }
    
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (IsGroundLayer(collision.gameObject.layer))
            groundContacts = Mathf.Max(0, groundContacts - 1);
            grounded = groundContacts > 0;
        
        
    }
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Door1"))
            NearDoor1 = true;
        if (other.CompareTag("Door2"))
            NearDoor2 = true;
        if (other.CompareTag("Door3"))
            NearDoor3 = true;
        if (other.CompareTag("Door4"))
            NearDoor4 = true;
        if (other.gameObject.CompareTag("Trap"))
            {
                SceneManager.LoadScene("Tutorial");
            }
        if (other.gameObject.CompareTag("Trap2"))
            {
                SceneManager.LoadScene("Map1");
            }
        if (other.gameObject.CompareTag("Trap3"))
            {
                SceneManager.LoadScene("Map2");
            }
        
    }
    public void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Door1"))
            NearDoor1 = false;
        if (other.CompareTag("Door2"))
            NearDoor2 = false;
        if (other.CompareTag("Door3"))
            NearDoor3 = false;
        if (other.CompareTag("Door4"))
            NearDoor4 = false;
    }
}