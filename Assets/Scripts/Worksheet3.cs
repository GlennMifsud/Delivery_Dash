using UnityEngine;
using Unity.VisualScripting;
using UnityEngine.InputSystem;

public class Worksheet3 : MonoBehaviour
{

       float move = 0.05f;
        
        float steer = 0.05f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }


    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            //transform.Translate(-move,0,0);
            rotateLeft();
        }

        else if (Keyboard.current.rightArrowKey.isPressed)
        {
            //transform.Translate(move,0,0);
            rotateRight();
        }

        else
            steer = 0;

        }
        
    void rotateLeft()
    {
        transform.Rotate(0,0,steer);
    }

    void rotateRight()
    {
        transform.Rotate(0,0,-steer);
    }
}
