using UnityEngine;

public class Algoritmo_8 : MonoBehaviour
{
    float velocidade = 8.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (velocidade > 10)
        {
            Debug.Log("Correndo muito rápido!");
        }else if(velocidade >= 5 && velocidade < 10)
        {
            Debug.Log("velocidade ideal.");
        }else
        {
            Debug.Log("Andando devagar.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
