using UnityEngine;

public class Algoritmo_13 : MonoBehaviour
{
    bool estaNoChao = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && estaNoChao)
        {
            Debug.Log("Pulo realizado com sucesso!");
            estaNoChao = false;
        }
    }
}
