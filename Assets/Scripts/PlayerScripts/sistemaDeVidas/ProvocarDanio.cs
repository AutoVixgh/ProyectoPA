using UnityEngine;

public class ProvocarDanio : MonoBehaviour
{
    [SerializeField] private vidaDelJugador vidaDelJugador;
    [SerializeField] private int danio = 1;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        vidaDelJugador objetivo = vidaDelJugador != null
            ? vidaDelJugador
            : collision.gameObject.GetComponent<vidaDelJugador>();

        if (objetivo != null)
        {
            objetivo.QuitarVida(danio);
        }
    }
}
