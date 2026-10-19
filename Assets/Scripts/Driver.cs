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

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.aKey.isPressed)
        {
            Debug.Log("Steer to the left");
        }

        if (Keyboard.current.dKey.isPressed)
        {
            Debug.Log("Steer to the right");
        }

        if (Keyboard.current.wKey.isPressed)
        {
            Debug.Log("Go forward");
        }

        if (Keyboard.current.sKey.isPressed)
        {
            Debug.Log("Go back");
        }
        transform.Rotate(0,0,steerSpeed * Time.deltaTime);
        transform.Translate(0,moveSpeed * Time.deltaTime,0);
    }
}
