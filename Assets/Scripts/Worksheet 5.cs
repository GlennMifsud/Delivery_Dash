using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Worksheet5 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log(collision.gameObject.name);
        
      
    }

    void OnTriggerEnter2D(Collider2D collision)
    {   
        if (collision.gameObject.CompareTag("Coin"))
        {
            Debug.Log(collision.gameObject.name);
        }
        
        if (collision.gameObject.name == "Enemy")
        {
            Debug.Log("Enemy Hit");
            PlayerHit();
        }

        else if (collision.gameObject.name == "Collision")
        {
            Debug.Log("Wall Hit");
        }
    }

    

    void PlayerHit()
    {
        Debug.Log("Ouch");
        transform.Translate(-2, 0, 0);
    }
}
