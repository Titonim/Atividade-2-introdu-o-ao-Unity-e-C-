using UnityEngine;

public class Algoritmo_12 : MonoBehaviour
{
    bool correndo = true;
    float energia = 100f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            correndo = !correndo;
        }
        if (correndo)
        {
             energia = energia - 0.1f;
             Debug.Log("Energia enquanto corre: " + energia);
        }
        
    }
}
