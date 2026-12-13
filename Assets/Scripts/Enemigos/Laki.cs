using UnityEngine;

public class EnemigoVoladorPiedras : MonoBehaviour
{
    [Header("Vuelo y Patrulla")]
    [SerializeField] private float velocidadVuelo = 3f;
    [SerializeField] private float distanciaPatrulla = 5f;
    [SerializeField] private float amplitudFlotacion = 0.25f;
    [SerializeField] private float frecuenciaFlotacion = 3f;
    [SerializeField] private bool spriteMiraIzquierdaPorDefecto = true;

    [Header("Ataque con Piedras")]
    [SerializeField] private GameObject piedraPrefab;
    [SerializeField] private Transform puntoLanzamiento;
    [SerializeField] private float rangoDeteccionJugador = 10f;
    [SerializeField] private float intervaloLanzamiento = 2f;
    [SerializeField] private float velocidadPiedra = 6f;
    [SerializeField] private bool apuntarAlJugador = true;

    [Header("Combate Cuerpo a Cuerpo")]
    [SerializeField] private int danioAlJugador = 1;
    [SerializeField] private float fuerzaReboteJugador = 10f;
    [SerializeField] private float margenAlturaCabeza = 0.2f;

    private Vector3 posicionInicial;
    private int direccion = -1;
    private float temporizadorAtaque;
    private Transform objetivoJugador;
    private SpriteRenderer spriteRenderer;
    private Collider2D enemigoCollider;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        enemigoCollider = GetComponent<Collider2D>();
    }

    void Start()
    {
        posicionInicial = transform.position;
        temporizadorAtaque = intervaloLanzamiento;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            objetivoJugador = playerObj.transform;
        }
    }

    void Update()
    {
        MoverEnElAire();
        GestionarLanzamiento();
    }

    private void MoverEnElAire()
    {
        float desplazamientoX = transform.position.x - posicionInicial.x;
        if (desplazamientoX <= -distanciaPatrulla)
        {
            direccion = 1;
        }
        else if (desplazamientoX >= distanciaPatrulla)
        {
            direccion = -1;
        }

        float nuevaX = transform.position.x + direccion * velocidadVuelo * Time.deltaTime;
        float nuevaY = posicionInicial.y + Mathf.Sin(Time.time * frecuenciaFlotacion) * amplitudFlotacion;
        transform.position = new Vector3(nuevaX, nuevaY, transform.position.z);

        if (spriteRenderer != null)
        {
            bool mirandoIzquierda = (direccion < 0);
            spriteRenderer.flipX = spriteMiraIzquierdaPorDefecto ? !mirandoIzquierda : mirandoIzquierda;
        }
    }

    private void GestionarLanzamiento()
    {
        if (piedraPrefab == null || objetivoJugador == null) return;

        float distancia = Vector2.Distance(transform.position, objetivoJugador.position);
        if (distancia > rangoDeteccionJugador) return;

        temporizadorAtaque -= Time.deltaTime;
        if (temporizadorAtaque <= 0f)
        {
            temporizadorAtaque = intervaloLanzamiento;
            LanzarPiedra();
        }
    }

    private void LanzarPiedra()
    {
        Vector3 spawnPos = puntoLanzamiento != null ? puntoLanzamiento.position : transform.position;
        GameObject piedra = Instantiate(piedraPrefab, spawnPos, Quaternion.identity);

        Rigidbody2D piedraRb = piedra.GetComponent<Rigidbody2D>();
        if (piedraRb != null)
        {
            Vector2 dirLanzamiento = apuntarAlJugador && objetivoJugador != null
                ? ((Vector2)objetivoJugador.position - (Vector2)spawnPos).normalized
                : Vector2.down;

            piedraRb.velocity = dirLanzamiento * velocidadPiedra;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
        vidaDelJugador vidaPlayer = collision.gameObject.GetComponent<vidaDelJugador>();

        bool estaCayendo = playerRb != null && playerRb.velocity.y <= 0.5f;
        float limiteCabeza = enemigoCollider != null ? enemigoCollider.bounds.max.y - margenAlturaCabeza : transform.position.y;

        bool pisoCabeza = false;
        foreach (ContactPoint2D contacto in collision.contacts)
        {
            if (estaCayendo && (contacto.normal.y < -0.35f || contacto.point.y >= limiteCabeza))
            {
                pisoCabeza = true;
                break;
            }
        }

        if (pisoCabeza)
        {
            if (playerRb != null)
            {
                playerRb.velocity = new Vector2(playerRb.velocity.x, fuerzaReboteJugador);
            }
            Destroy(gameObject);
        }
        else if (vidaPlayer != null)
        {
            vidaPlayer.QuitarVida(danioAlJugador);
        }
    }
}