using UnityEngine;

public class Algoritmo_3 : MonoBehaviour
{
    float energia = 50f;
    int vida = 85;
    bool temMascaraDeGas = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Pontos de Vida: " + vida);
        Debug.Log("Energia: " + energia);
        Debug.Log("Está usando mascara de gás: " + temMascaraDeGas);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
