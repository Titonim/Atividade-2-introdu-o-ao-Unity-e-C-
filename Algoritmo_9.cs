using UnityEngine;

public class Algoritmo_9 : MonoBehaviour
{
    int xpAtual = 36, xpNecessario = 30, nivel = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(xpAtual >= xpNecessario)
        {
            nivel++;
            Debug.Log("Level up, Nivel: " + nivel + $" xp atual: {xpAtual - xpNecessario}");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
