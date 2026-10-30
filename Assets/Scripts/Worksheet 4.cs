using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Worksheet4 : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float steerSpeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    int steer, move;
    void Update()
    {
        HandleMovement();
       
    }

    void HandleMovement()
    {
         if (Keyboard.current.wKey.isPressed)
        {
            move = 2;
            if (Keyboard.current.spaceKey.isPressed)
            {
                Debug.Log("Up");
            }
        }

        else if (Keyboard.current.sKey.isPressed)
        {
            move = -2;

            if (Keyboard.current.spaceKey.isPressed)
            {
                Debug.Log("down");
            }
        }

        else
            move = 0;

        
        if (Keyboard.current.aKey.isPressed)
        {
            transform.Translate(-move * moveSpeed * Time.deltaTime,0,0);

            if (Keyboard.current.spaceKey.isPressed)
            {
                Debug.Log("left");
            }
        }

        else if (Keyboard.current.dKey.isPressed)
        {
            transform.Translate(move * moveSpeed * Time.deltaTime,0,0);

            if (Keyboard.current.spaceKey.isPressed)
            {
                Debug.Log("right");
            }
        }

        else
            steer = 0;
    }

    void HandleRotation()
    {
        
    }
}
