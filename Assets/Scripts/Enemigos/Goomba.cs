using UnityEngine;

public class EnemigoGoomba : MonoBehaviour
{
    [Header("Movimiento y Detección")]
    [SerializeField] private float velocidad = 2.5f;
    [SerializeField] private float distanciaDeteccionSuelo = 0.6f;
    [SerializeField] private float distanciaDeteccionPared = 0.45f;
    [SerializeField] private LayerMask capaSuelo;
    [SerializeField] private Transform puntoDeteccionBorde;
    [SerializeField] private bool spriteMiraIzquierdaPorDefecto = true;

    [Header("Combate")]
    [SerializeField] private int danioAlJugador = 1;
    [SerializeField] private float fuerzaReboteJugador = 10f;
    [SerializeField] private float margenAlturaCabeza = 0.2f;
    [SerializeField] private AudioClip sonidoMuerte;

    private int direccion = -1; // -1 = izquierda, 1 = derecha
    private SpriteRenderer spriteRenderer;
    private Collider2D enemigoCollider;
    private Rigidbody2D rb;
    private bool estaMuerto = false;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        enemigoCollider = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        ActualizarOrientacion();
    }

    void FixedUpdate()
    {
        if (estaMuerto) return;

        Vector2 origen = puntoDeteccionBorde != null
            ? (Vector2)puntoDeteccionBorde.position
            : (Vector2)transform.position + Vector2.right * (direccion * 0.4f);

        bool haySueloAdelante = Physics2D.Raycast(origen, Vector2.down, distanciaDeteccionSuelo, capaSuelo);
        bool hayParedAdelante = Physics2D.Raycast(transform.position, Vector2.right * direccion, distanciaDeteccionPared, capaSuelo);

        if (!haySueloAdelante || hayParedAdelante)
        {
            Girar();
        }

        if (rb != null && rb.bodyType == RigidbodyType2D.Dynamic)
        {
            rb.velocity = new Vector2(direccion * velocidad, rb.velocity.y);
        }
        else
        {
            transform.Translate(Vector2.right * direccion * velocidad * Time.fixedDeltaTime);
        }
    }

    private void Girar()
    {
        direccion *= -1;
        ActualizarOrientacion();
    }

    private void ActualizarOrientacion()
    {
        if (spriteRenderer == null) return;
        bool mirandoIzquierda = (direccion < 0);
        spriteRenderer.flipX = spriteMiraIzquierdaPorDefecto ? !mirandoIzquierda : mirandoIzquierda;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (estaMuerto || !collision.gameObject.CompareTag("Player")) return;

        Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
        vidaDelJugador vidaPlayer = collision.gameObject.GetComponent<vidaDelJugador>();

        if (EsPisotónEnCabeza(collision, playerRb))
        {
            if (playerRb != null)
            {
                playerRb.velocity = new Vector2(playerRb.velocity.x, fuerzaReboteJugador);
            }
            Morir();
        }
        else if (vidaPlayer != null)
        {
            vidaPlayer.QuitarVida(danioAlJugador);
        }
    }

    private bool EsPisotónEnCabeza(Collision2D collision, Rigidbody2D playerRb)
    {
        if (playerRb == null || enemigoCollider == null) return false;

        bool estaCayendo = playerRb.velocity.y <= 0.5f;
        float limiteCabeza = enemigoCollider.bounds.max.y - margenAlturaCabeza;

        foreach (ContactPoint2D contacto in collision.contacts)
        {
            if (estaCayendo && (contacto.normal.y < -0.35f || contacto.point.y >= limiteCabeza))
            {
                return true;
            }
        }

        return false;
    }

    private void Morir()
    {
        estaMuerto = true;
        if (sonidoMuerte != null)
        {
            AudioSource.PlayClipAtPoint(sonidoMuerte, transform.position);
        }
        Destroy(gameObject);
    }
}