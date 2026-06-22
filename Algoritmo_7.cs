using UnityEngine;

public class Algoritmo_7 : MonoBehaviour
{
    bool temChaveDoLaboratorio = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(temChaveDoLaboratorio == true)
        {
            Debug.Log("Porta destrancada!");
        }
        else
        {
            Debug.Log("Encontre a chave para prosseguir.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
