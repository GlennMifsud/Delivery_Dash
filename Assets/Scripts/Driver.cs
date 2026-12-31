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
    [SerializeField] TMP_Text boostText;
    [SerializeField] TMP_Text pickupText;
    [SerializeField] TMP_Text counter;
    [SerializeField] TMP_Text score;
    [SerializeField] TMP_Text HealthText;
    [SerializeField] AudioClip pickupSFX;
    [SerializeField] float pickupVol = 0.5f;
    [SerializeField] AudioClip deliverySFX;
    [SerializeField] float deliverVol = 0.5f;
    
    int totalItemscollected = 0;
    const int maxItems = 7;
    bool hasPackage = false;
    int health = 100;

    int points = 0;
   // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boostText.gameObject.SetActive(false);
        pickupText.gameObject.SetActive(false);
        counter.SetText("Collected 0 / " + maxItems);
        score.SetText("Score: 0");
        HealthText.SetText("Health: " + health);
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
        if (collision.gameObject.CompareTag("Bump"))
        {
            boostText.gameObject.SetActive(false);
            Debug.Log("Slowed down");
            currentSpeed = regularSpeed;
            Destroy(collision.gameObject);
            health = health - 20;
            HealthText.SetText("Health: " + health);

            if(health <= 0)
            {
                Object.FindAnyObjectByType<GameManager>().TriggerGameOver();
            }
        } 
    }

    void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Pickup Package") && !hasPackage)
        {
            pickupText.gameObject.SetActive(true); //this shows the text in the top right corner
            Debug.Log("Package Collected");
            collected+=1;
            Debug.Log(collected);
            totalItemscollected++;
            counter.SetText("Counter " + totalItemscollected + " / " + maxItems);

            
            GetComponent<ParticleSystem>().Play();
            AudioSource.PlayClipAtPoint(pickupSFX, collision.gameObject.transform.position, pickupVol);

            Destroy(collision.gameObject); 
            hasPackage = true;
        }
        else if(collision.gameObject.CompareTag("Customer 10")){
            if (hasPackage)
            {
                pickupText.gameObject.SetActive(false);
                collected = collected-1;
                Debug.Log(collected);
                Debug.Log("Package delivered");
                hasPackage = false;
                GetComponent<ParticleSystem>().Stop();
                AudioSource.PlayClipAtPoint(deliverySFX, collision.gameObject.transform.position, deliverVol);
                points = points + 10;
                score.SetText("Points: " + points);
            }

            else
            {
                Debug.Log("You dont have a package to give");
            }
        } 

        else if(collision.gameObject.CompareTag("Customer 20"))
        { 
            
            if (hasPackage)
            {
                pickupText.gameObject.SetActive(false);
                collected = collected-1;
                Debug.Log(collected);
                Debug.Log("Package delivered");
                hasPackage = false;
                GetComponent<ParticleSystem>().Stop();
                points = points + 20;
                score.SetText("Points: " + points);
            }

            else
            {
                Debug.Log("You dont have a package to give");
            }
        }

        else if(collision.gameObject.CompareTag("Customer 30"))
        { 
            Debug.Log(collision.gameObject.tag);
            if (hasPackage)
            {
                pickupText.gameObject.SetActive(false);
                collected = collected-1;
                Debug.Log(collected);
                Debug.Log("Package delivered");
                hasPackage = false;
                GetComponent<ParticleSystem>().Stop();
                points = points + 30;
                score.SetText("Points: " + points);
            }

            else
            {
                Debug.Log("You dont have a package to give");
            }
        }
                
        
        

        else if(collision.gameObject.CompareTag("Boost"))
        {
            boostText.gameObject.SetActive(true);
            Debug.Log("Boosted speed");
            currentSpeed = boostSpeed;
            Destroy(collision.gameObject);
        }

    
    }
}