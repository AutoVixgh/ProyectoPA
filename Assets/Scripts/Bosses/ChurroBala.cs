using UnityEngine;

public class ChurroBala : MonoBehaviour
{
    [Header("Movimiento y Vida")]
    [SerializeField] private float velocidad = 7f;
    [SerializeField] private float tiempoDeVida = 4f;
    [SerializeField] private int danio = 1;

    [Header("Colisión con Escenario")]
    [SerializeField] private LayerMask capaSuelo;

    private Vector2 direccion = Vector2.left;

    public void Configurar(Vector2 nuevaDireccion, float nuevaVelocidad, int nuevoDanio)
    {
        direccion = nuevaDireccion.normalized;
        velocidad = nuevaVelocidad;
        danio = nuevoDanio;

        if (direccion.x > 0f)
        {
            Vector3 escala = transform.localScale;
            escala.x = -Mathf.Abs(escala.x);
            transform.localScale = escala;
        }
    }

    void Start()
    {
        Destroy(gameObject, tiempoDeVida);
    }

    void Update()
    {
        transform.Translate(direccion * velocidad * Time.deltaTime, Space.World);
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

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            vidaDelJugador vidaPlayer = collision.gameObject.GetComponent<vidaDelJugador>();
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