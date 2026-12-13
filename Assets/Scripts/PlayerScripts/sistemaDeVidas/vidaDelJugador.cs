using System.Collections;
using UnityEngine;

public class vidaDelJugador : MonoBehaviour
{
    [Header("Vida")]
    public int vidaMaxima = 4;
    public int vida { get; private set; }

    [Header("Invulnerabilidad")]
    [SerializeField] private float tiempoInvulnerable = 0.8f;
    [SerializeField] private float intervaloParpadeo = 0.1f;
    private bool esInvulnerable = false;
    private bool estaMuerto = false;

    [Header("Referencias")]
    [SerializeField] private SpriteRenderer playerSr;
    [SerializeField] private movimientoDelJugador playerMovement;
    [SerializeField] private GameOver gameOver;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip sonidoDanio;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (playerSr == null) playerSr = GetComponent<SpriteRenderer>();
        if (playerMovement == null) playerMovement = GetComponent<movimientoDelJugador>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        vida = vidaMaxima;
        estaMuerto = false;
        esInvulnerable = false;
    }

    public void QuitarVida(int danio)
    {
        if (estaMuerto || esInvulnerable || danio <= 0) return;

        vida = Mathf.Max(0, vida - danio);

        if (audioSource != null)
        {
            if (sonidoDanio != null)
                audioSource.PlayOneShot(sonidoDanio);
            else if (audioSource.clip != null)
                audioSource.Play();
        }

        if (vida <= 0)
        {
            Morir();
            return;
        }

        StartCoroutine(RutinaInvulnerabilidad());
    }

    public void CurarVida(int cantidad)
    {
        if (estaMuerto || cantidad <= 0) return;
        vida = Mathf.Min(vidaMaxima, vida + cantidad);
    }

    private IEnumerator RutinaInvulnerabilidad()
    {
        esInvulnerable = true;
        float transcurrido = 0f;

        while (transcurrido < tiempoInvulnerable)
        {
            if (playerSr != null)
                playerSr.enabled = !playerSr.enabled;

            yield return new WaitForSeconds(intervaloParpadeo);
            transcurrido += intervaloParpadeo;
        }

        if (playerSr != null && !estaMuerto)
            playerSr.enabled = true;

        esInvulnerable = false;
    }

    private void Morir()
    {
        estaMuerto = true;
        StopAllCoroutines();

        if (playerSr != null)
            playerSr.enabled = false;

        if (playerMovement != null)
            playerMovement.enabled = false;

        if (rb != null)
            rb.velocity = Vector2.zero;

        if (gameOver != null)
            gameOver.ActivarGameOver();
    }
}