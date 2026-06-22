using UnityEngine;

public class Algoritmo_4 : MonoBehaviour
{
    int vida = 100, dano = 15;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Vida: " + vida);
        Debug.Log("Dano de inimigo!");
        Debug.Log($"Vida:  { vida - dano}");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
