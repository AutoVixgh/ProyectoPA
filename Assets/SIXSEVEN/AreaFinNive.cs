using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class AreaFinDeNivel : MonoBehaviour
{
    [Header("Comportamiento al llegar a la meta")]
    [Tooltip("Si está marcado, pasa directo al siguiente nivel tras el retraso. Si no, abre el VictoryPanel.")]
    [SerializeField] private bool pasarDirectoAlSiguienteNivel = true;
    [SerializeField] private float retrasoAntesDeCambiar = 1.0f;

    [Header("Selección de Escena (Opcional)")]
    [Tooltip("Déjalo vacío para cargar automáticamente la siguiente escena en Build Settings.")]
    [SerializeField] private string nombreSiguienteEscena = "";
    [SerializeField] private string nombreEscenaAlTerminarJuego = "MenuPrincipal";

    [Header("Referencias Opcionales")]
    [SerializeField] private VictoryPanel victoryPanel;
    [SerializeField] private AudioClip sonidoMeta;

    private bool nivelCompletado = false;

    private void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (nivelCompletado || !collision.CompareTag("Player")) return;

        nivelCompletado = true;
        Time.timeScale = 1f;

        if (sonidoMeta != null)
        {
            AudioSource.PlayClipAtPoint(sonidoMeta, transform.position);
        }

        movimientoDelJugador movimiento = collision.GetComponent<movimientoDelJugador>();
        if (movimiento != null)
        {
            movimiento.enabled = false;
        }

        Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
        }

        if (!pasarDirectoAlSiguienteNivel && victoryPanel != null)
        {
            victoryPanel.activarVictoria();
        }
        else
        {
            StartCoroutine(CargarSiguienteNivel());
        }
    }

    private IEnumerator CargarSiguienteNivel()
    {
        if (retrasoAntesDeCambiar > 0f)
        {
            yield return new WaitForSecondsRealtime(retrasoAntesDeCambiar);
        }

        Time.timeScale = 1f;

        if (!string.IsNullOrWhiteSpace(nombreSiguienteEscena))
        {
            SceneManager.LoadScene(nombreSiguienteEscena);
            yield break;
        }

        int siguienteIndice = SceneManager.GetActiveScene().buildIndex + 1;

        if (siguienteIndice < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(siguienteIndice);
        }
        else if (!string.IsNullOrWhiteSpace(nombreEscenaAlTerminarJuego) &&
                 Application.CanStreamedLevelBeLoaded(nombreEscenaAlTerminarJuego))
        {
            SceneManager.LoadScene(nombreEscenaAlTerminarJuego);
        }
        else
        {
            Debug.Log("[AreaFinDeNivel] ¡Último nivel completado! No hay más escenas en Build Settings.");
        }
    }
}