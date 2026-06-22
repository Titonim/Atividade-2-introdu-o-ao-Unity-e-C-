using UnityEngine;

public class Algoritmo_11 : MonoBehaviour
{
    int lixoColetado = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       if(Input.GetKeyDown(KeyCode.E)){
            lixoColetado++;
        }
        Debug.Log("Lixo coletado: " + lixoColetado);
    
    }
}
