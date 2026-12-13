using System.Collections;
using UnityEngine;

public class BossRataChurro : MonoBehaviour
{
    [Header("Vida del Jefe")]
    [SerializeField] private int vidaMaxima = 10;
    [SerializeField] private int danioSaltoNormal = 1;
    [SerializeField] private int multiplicadorSlam = 2;
    private int vidaActual;

    [Header("Movimiento Lateral (Sin Saltar)")]
    [SerializeField] private float velocidadMovimiento = 2.5f;
    [SerializeField] private float distanciaPatrulla = 4f;
    [SerializeField] private bool spriteMiraIzquierdaPorDefecto = true;

    [Header("Ataque con Churro")]
    [SerializeField] private float intervaloAtaque = 2f;
    [SerializeField] private float duracionGolpeChurro = 0.25f;
    [SerializeField] private GameObject hitboxChurro;
    [SerializeField] private Transform puntoAtaqueChurro;
    [SerializeField] private GameObject proyectilChurroPrefab;
    [SerializeField] private float velocidadChurro = 7f;
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Daño al Jugador y Rebote")]
    [SerializeField] private int danioContactoJugador = 1;
    [SerializeField] private float fuerzaReboteJugador = 6f;
    [SerializeField] private float fuerzaEmpujeIzquierdaAlPisar = 12f;
    [SerializeField] private float duracionEmpujeIzquierda = 0.2f;
    [SerializeField] private float margenAlturaCabeza = 0.25f;

    [Header("Audio y Logro de Derrota")]
    [SerializeField] private AudioSource audioSourceBoss;
    [SerializeField] private AudioClip sonidoDanioBoss;
    [SerializeField] private string tituloLogro = "¡Churro aplastado!";
    [SerializeField] private string descripcionLogro = "Derrotaste a la rata gigante del churro.";
    [SerializeField] private Sprite iconoLogro;
    [SerializeField] private AudioClip sonidoLogroDerrota;

    private Vector3 posicionInicial;
    private int direccionMovimiento = -1; // -1 = izquierda, 1 = derecha
    private float temporizadorAtaque;
    private Collider2D bossCollider;

    void Awake()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (animator == null) animator = GetComponent<Animator>();
        bossCollider = GetComponent<Collider2D>();
        if (audioSourceBoss == null)
        {
            audioSourceBoss = GetComponent<AudioSource>();
        }
    }

    void Start()
    {
        vidaActual = vidaMaxima;
        posicionInicial = transform.position;
        temporizadorAtaque = intervaloAtaque;

        ConfigurarOrientacionFija();

        if (hitboxChurro != null)
        {
            hitboxChurro.SetActive(false);
        }
    }

    void Update()
    {
        MoverLateralmente();
        GestionarAtaquePeriodico();
    }

    private void ConfigurarOrientacionFija()
    {
        if (spriteRenderer == null) return;

        // El jefe siempre mira hacia la izquierda
        spriteRenderer.flipX = !spriteMiraIzquierdaPorDefecto;
    }

    private void MoverLateralmente()
    {
        ConfigurarOrientacionFija();

        transform.Translate(Vector2.right * direccionMovimiento * velocidadMovimiento * Time.deltaTime);

        float desplazamientoX = transform.position.x - posicionInicial.x;
        if (desplazamientoX <= -distanciaPatrulla)
        {
            direccionMovimiento = 1;
        }
        else if (desplazamientoX >= distanciaPatrulla)
        {
            direccionMovimiento = -1;
        }
    }

    private void GestionarAtaquePeriodico()
    {
        temporizadorAtaque -= Time.deltaTime;
        if (temporizadorAtaque <= 0f)
        {
            temporizadorAtaque = intervaloAtaque;
            StartCoroutine(EjecutarAtaqueChurro());
        }
    }

    private IEnumerator EjecutarAtaqueChurro()
    {
        if (animator != null)
        {
            animator.SetTrigger("AtaqueChurro");
        }

        if (hitboxChurro != null)
        {
            hitboxChurro.SetActive(true);
        }

        if (proyectilChurroPrefab != null)
        {
            Vector3 spawnPos = puntoAtaqueChurro != null ? puntoAtaqueChurro.position : transform.position;
            GameObject churroObj = Instantiate(proyectilChurroPrefab, spawnPos, Quaternion.identity);

            Rigidbody2D churroRb = churroObj.GetComponent<Rigidbody2D>();
            if (churroRb != null)
            {
                churroRb.velocity = Vector2.left * velocidadChurro;
            }
        }

        yield return new WaitForSeconds(duracionGolpeChurro);

        if (hitboxChurro != null)
        {
            hitboxChurro.SetActive(false);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
        vidaDelJugador vidaPlayer = collision.gameObject.GetComponent<vidaDelJugador>();
        SlamAbility slamPlayer = collision.gameObject.GetComponent<SlamAbility>();

        if (EsPisotónEnCabeza(collision, playerRb))
        {
            bool hizoSlam = slamPlayer != null && slamPlayer.EstaHaciendoSlam;
            int danioFinal = hizoSlam ? danioSaltoNormal * multiplicadorSlam : danioSaltoNormal;

            RecibirDanio(danioFinal);

            movimientoDelJugador movPlayer = collision.gameObject.GetComponent<movimientoDelJugador>();
            Vector2 impulsoSalida = new Vector2(-Mathf.Abs(fuerzaEmpujeIzquierdaAlPisar), fuerzaReboteJugador);

            if (movPlayer != null)
            {
                movPlayer.AplicarEmpuje(impulsoSalida, duracionEmpujeIzquierda);
            }
            else if (playerRb != null)
            {
                playerRb.velocity = impulsoSalida;
            }
        }
        else if (vidaPlayer != null)
        {
            vidaPlayer.QuitarVida(danioContactoJugador);
        }
    }

    private bool EsPisotónEnCabeza(Collision2D collision, Rigidbody2D playerRb)
    {
        if (playerRb == null || bossCollider == null) return false;

        bool estaCayendo = playerRb.velocity.y <= 0.5f;
        float limiteSuperiorCabeza = bossCollider.bounds.max.y - margenAlturaCabeza;

        foreach (ContactPoint2D contacto in collision.contacts)
        {
            if (estaCayendo && (contacto.normal.y < -0.35f || contacto.point.y >= limiteSuperiorCabeza))
            {
                return true;
            }
        }

        return false;
    }

    public void RecibirDanio(int cantidad)
    {
        if (cantidad <= 0 || vidaActual <= 0) return;

        vidaActual = Mathf.Max(0, vidaActual - cantidad);
        Debug.Log($"[BossRataChurro] Vida restante: {vidaActual}/{vidaMaxima}");

        if (audioSourceBoss != null && sonidoDanioBoss != null)
        {
            audioSourceBoss.PlayOneShot(sonidoDanioBoss);
        }

        if (vidaActual <= 0)
        {
            DerrotarJefe();
        }
    }

    private void DerrotarJefe()
    {
        StopAllCoroutines();
        if (hitboxChurro != null) hitboxChurro.SetActive(false);

        if (NotificacionLogroUI.Instancia != null)
        {
            NotificacionLogroUI.Instancia.MostrarLogro(
                tituloLogro,
                descripcionLogro,
                iconoLogro,
                sonidoLogroDerrota
            );
        }

        Destroy(gameObject);
    }
}