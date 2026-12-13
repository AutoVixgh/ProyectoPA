using UnityEngine;
using UnityEngine.UI;

public class vidaDelJugadorUI : MonoBehaviour
{
    [SerializeField] private Sprite corazonVacio;
    [SerializeField] private Sprite corazonLleno;
    [SerializeField] private Image[] ArrayDeVidas;
    [SerializeField] private vidaDelJugador vidaDelJugador;

    private int ultimaVida = -1;
    private int ultimaVidaMaxima = -1;

    void Update()
    {
        if (vidaDelJugador == null || ArrayDeVidas == null) return;

        int vidaActual = vidaDelJugador.vida;
        int vidaMaxActual = vidaDelJugador.vidaMaxima;

        if (vidaActual == ultimaVida && vidaMaxActual == ultimaVidaMaxima) return;

        ultimaVida = vidaActual;
        ultimaVidaMaxima = vidaMaxActual;

        for (int i = 0; i < ArrayDeVidas.Length; i++)
        {
            if (ArrayDeVidas[i] == null) continue;

            if (i < vidaMaxActual)
            {
                ArrayDeVidas[i].enabled = true;
                ArrayDeVidas[i].sprite = (i < vidaActual) ? corazonLleno : corazonVacio;
            }
            else
            {
                ArrayDeVidas[i].enabled = false;
            }
        }
    }
}