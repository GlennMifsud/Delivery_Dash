using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Driver : MonoBehaviour
{
    
   
   [SerializeField] float moveSpeed = 0.01f;
   [SerializeField] float steerSpeed;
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

    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Driver capsule hit an object " + collision.gameObject.name);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Driver capsule triggered an object " + collision.gameObject.name);
    }
}
