using UnityEngine;

public class Jogador : MonoBehaviour
{
    public string nomeDoPersonagem = "Pixel";
    [SerializeField] private int vida = 3;
    [SerializeField] private float velocidade = 5.5f;
    private bool estaVivo = true;

    void Start()
    {
        Debug.Log("O jogador entrou na cena!");
        Debug.Log("Nome: " + nomeDoPersonagem + " | Vida: " + vida);
        Debug.Log("Velocidade: " + velocidade + " | Vivo? " + estaVivo);
    }

    void Update()
    {

    }
}
