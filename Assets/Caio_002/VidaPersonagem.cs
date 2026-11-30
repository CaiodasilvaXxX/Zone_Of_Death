
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class VidaPlayer : MonoBehaviour
{
    public float vidaMaxima = 100f;
    public float vidaAtual;

    public Slider barraDeVida;
    public Image imagemBarra;

    public GameObject telaGameOver;

    void Start()
    {
        vidaAtual = vidaMaxima;

        barraDeVida.maxValue = vidaMaxima;
        barraDeVida.value = vidaAtual;

        telaGameOver.SetActive(false);
    }

    public void ReceberDano(float dano)
    {
        if (vidaAtual <= 0) return;

        vidaAtual -= dano;
        vidaAtual = Mathf.Clamp(vidaAtual, 0, vidaMaxima);

        StopAllCoroutines();
        StartCoroutine(AtualizarBarra());

        StartCoroutine(PiscarBarra());

        if (vidaAtual <= 0)
        {
            Morrer();
        }
    }

    IEnumerator AtualizarBarra()
    {
        while (Mathf.Abs(barraDeVida.value - vidaAtual) > 0.1f)
        {
            barraDeVida.value = Mathf.Lerp(
                barraDeVida.value,
                vidaAtual,
                Time.deltaTime * 5f
            );

            yield return null;
        }

        barraDeVida.value = vidaAtual;
    }

    IEnumerator PiscarBarra()
    {
        imagemBarra.color = Color.red;

        yield return new WaitForSeconds(0.2f);

        imagemBarra.color = Color.green;
    }

    void Morrer()
    {
        telaGameOver.SetActive(true);
        Time.timeScale = 0f;
    }
}
    