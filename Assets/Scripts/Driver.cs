using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Driver : MonoBehaviour
{
    
   
   [SerializeField] float regularSpeed = 5f; //imp to use f
   [SerializeField] float currentSpeed = 5f;
   [SerializeField] float steerSpeed;
   [SerializeField] float boostSpeed = 10f;
   [SerializeField] float delaySeconds = 0.3f; //imp to use f
   
   
   [SerializeField]
   bool hasPackage = false;
   // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
          
    }

    int steer, move;
    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.aKey.isPressed)
        {
            steer = 1;
        }

        else if (Keyboard.current.dKey.isPressed)
        {
            steer = -1;
        }

        else
            steer = 0;

        if (Keyboard.current.wKey.isPressed)
        {
            move = 2;
        }

        else if (Keyboard.current.sKey.isPressed)
        {
            move = -2;
        }

        else
            move = 0;
        transform.Rotate(0,0,steer *steerSpeed * Time.deltaTime);
        transform.Translate(0,move * currentSpeed * Time.deltaTime,0);
    }

    int collected = 0;

    void OnCollisionEnter2D(Collision2D collision)
    {
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Pickup Package") && !hasPackage)
        {
            Debug.Log("Package Collected");
            collected+=1;
            Debug.Log(collected);

            GetComponent<ParticleSystem>().Play();

            Destroy(collision.gameObject); 
            hasPackage = true;
        }
        else if(collision.gameObject.CompareTag("Customer")){
            if (hasPackage)
            {

                collected = collected-1;
                Debug.Log(collected);
                Debug.Log("Package delivered");
                hasPackage = false;
                GetComponent<ParticleSystem>().Stop();

                
            }
                
            else
            {
                Debug.Log("You dont have a package to give");
            }
        }

        else if(collision.gameObject.CompareTag("Boost"))
        {
            Debug.Log("Boosted speed");
            currentSpeed = boostSpeed;
            Destroy(collision.gameObject);
        }

        else if(collision.gameObject.CompareTag("Bump"))
        {
            Debug.Log("Slowed down");
            currentSpeed = regularSpeed;
            Destroy(collision.gameObject);
        }

    }
}