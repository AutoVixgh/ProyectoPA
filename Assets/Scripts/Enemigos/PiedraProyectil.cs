using UnityEngine;

public class PiedraProyectil : MonoBehaviour
{
    [SerializeField] private int danio = 1;
    [SerializeField] private float tiempoVida = 4f;
    [SerializeField] private LayerMask capaSuelo;

    void Start()
    {
        Destroy(gameObject, tiempoVida);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            vidaDelJugador vidaPlayer = collision.GetComponent<vidaDelJugador>();
            if (vidaPlayer != null)
            {
                vidaPlayer.QuitarVida(danio);
            }
            Destroy(gameObject);
            return;
        }

        if (((1 << collision.gameObject.layer) & capaSuelo) != 0)
        {
            Destroy(gameObject);
        }
    }
}
