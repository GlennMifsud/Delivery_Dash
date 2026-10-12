using UnityEngine;

public class Method_01 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Welcome(); 
    }

    // Update is called once per frame
    void Update()
    {
        

    }

    void Welcome(string name = "Glenn")
        {
            print("Welcome to class " + name + " " + gameObject.name);
        }

    
   
}
 