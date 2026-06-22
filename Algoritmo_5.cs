using UnityEngine;

public class Algoritmo_5 : MonoBehaviour
{
    int sementes = 50;
    double sobra;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sobra = 3% sementes;
        Debug.Log($"1º canteiros ecologicos: {sementes / 3}");
        Debug.Log($"2º canteiros ecologicos: {sementes / 3}");
        Debug.Log($"3º canteiros ecologicos: {sementes / 3}");
        Debug.Log("sobra de sementes: " + sobra);  
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
