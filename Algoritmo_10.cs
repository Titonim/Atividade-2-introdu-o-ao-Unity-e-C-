using UnityEngine;

public class Algoritmo_10 : MonoBehaviour
{
    bool estaComEscudo = true;
    int dano = 20, vida = 100;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Vida: " + vida);
        Debug.Log("dano recebido!");
        if (estaComEscudo == false)
        {
            vida = vida - dano;
            Debug.Log("Vida: " + vida);
        }
        else
        {
            vida = vida - (dano / 2);
            Debug.Log("Vida: " + vida);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
