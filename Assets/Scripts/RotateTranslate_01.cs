using System;
using UnityEngine;

public class RotateTranslate_01 : MonoBehaviour
{
    private float moveSpeed;
    private int maxHealth = 100;
    private int currentHealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private float spin = 3f;
    private float move = 0.05f;

    private int frameCounter = 0;
    void Start()
    {
        
        currentHealth = maxHealth;
        takeDamage(30);
        takeDamage(30);
        takeDamage(30);


    }

    // Update is called once per frame
    void Update()
    {
        // Vector3.forward represents the Z-axis (0, 0, 1)
        // Multiplying by Time.deltaTime ensures smooth, framerate-independent rotation
        //transform.Rotate(new Vector3(0,0,spin));
        //transform.Rotate(new Vector3(0,0,2f));
       // gameObject.transform.Translate(new Vector3(move,0,0));
        //if (frameCounter <= 300)
        {
            nudgeAndSpin();     
            frameCounter++;      
        }
    } 
    
    void SetSpeed(float speed)
    {
        this.moveSpeed = speed;
    }

    void Show(int number)
    {
        
    }

    void Show(string text)
    {
        Debug.Log(text);
    }

    void takeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth < 0)
        {
            currentHealth = 0;
            Die();
        }

        Show("Remaining Health: " + currentHealth);
    }

    void Die()
    {
        Show("Player Dies");
        gameObject.SetActive(false);
    }

    float x = 0;
    void nudgeAndSpin()
    {
        gameObject.transform.Translate(new Vector3(x * Time.deltaTime,0,0), Space.World);
        gameObject.transform.Rotate(new Vector3(0,0,2));
        x+= 0.005f;
    }
}
