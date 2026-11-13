using UnityEngine;
using Unity.VisualScripting;
using UnityEngine.InputSystem;

public class Worksheet3 : MonoBehaviour
{

       //float moveSpeed = 0.05f;
        
        //float steerSpeed = 0.00001f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }


    // Update is called once per frame
    int steer, move;
    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.aKey.isPressed)
        {
            steer = 100;
        }

        else if (Keyboard.current.dKey.isPressed)
        {
            steer = -100;
        }

        else
            steer = 0;

        if (Keyboard.current.wKey.isPressed)
        {
            move = 10;
        }

        else if (Keyboard.current.sKey.isPressed)
        {
            move = -10;
        }

        else
            move = 0;
        transform.Rotate(0,0,steer * Time.deltaTime);
        transform.Translate(0,move * Time.deltaTime,0);
    }

        
   // void rotateLeft()
    //{
     //   transform.Rotate(0,0,steer);
   // }

   // void rotateRight()
    //{
     //   transform.Rotate(0,0,-steer);
    //}
}


