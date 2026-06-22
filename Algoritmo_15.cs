using UnityEngine;

public class Algoritmo_15 : MonoBehaviour
{
    bool jogoPausado = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.Escape))
        {
            jogoPausado = !jogoPausado;
            Debug.Log(jogoPausado ? "Jogo pausado..." : "Jogo ativo");
        }
    }
}
