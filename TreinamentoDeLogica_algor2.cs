using UnityEngine;

public class TreinamentoDeLogica_algor2 : MonoBehaviour
{
    int inimigosDerrotados = 5, pontosDeInInimigos = 10, totaisDePontos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        totaisDePontos = inimigosDerrotados * pontosDeInInimigos;
        Debug.Log("Total de pontos: " + totaisDePontos);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
