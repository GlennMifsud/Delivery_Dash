using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Driver : MonoBehaviour
{
    
   
   [SerializeField] float moveSpeed = 0.01f; //imp to use f
   [SerializeField] float steerSpeed;
   [SerializeField] float delaySeconds = 0.3f; //imp to use f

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
            steer = 30;
        }

        else if (Keyboard.current.dKey.isPressed)
        {
            steer = -30;
        }

        else
            steer = 0;

        if (Keyboard.current.wKey.isPressed)
        {
            move = -2;
        }

        else if (Keyboard.current.sKey.isPressed)
        {
            move = 2;
        }

        else
            move = 0;
        transform.Rotate(0,0,steer *steerSpeed * Time.deltaTime);
        transform.Translate(0,move * moveSpeed * Time.deltaTime,0);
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
        else if(collision.gameObject.CompareTag("Monster")){
            if (hasPackage)
            {

                collected = collected-1;
                Debug.Log(collected);
                Debug.Log("Package delivered");

                GetComponent<ParticleSystem>().Stop();

                hasPackage = false;
            }
                
            else
            {
                Debug.Log("You dont have a package to give");
            }
        }
    }
}