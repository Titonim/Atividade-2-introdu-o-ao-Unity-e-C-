using UnityEngine;

public class Algoritmo_14 : MonoBehaviour
{
    float distancia = 4f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            if(distancia <= 5)
            {
                Debug.Log("Perigo eminente!");
            }
            else
            {
                Debug.Log("Área segura.");
            }
        }
    }
}
