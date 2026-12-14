using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NotificacionLogroUI : MonoBehaviour
{
    public static NotificacionLogroUI Instancia { get; private set; }

    [Header("Referencias UI")]
    [SerializeField] private GameObject contenedorLogro;
    [SerializeField] private TMP_Text textoTitulo;
    [SerializeField] private TMP_Text textoDescripcion;
    [SerializeField] private Image iconoLogro;

    [Header("Tiempos y Audio")]
    [SerializeField] private float duracionVisible = 3.5f;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip sonidoLogro;

    private Coroutine rutinaActual;

    void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (contenedorLogro != null)
        {
            contenedorLogro.SetActive(false);
        }
    }

    public void MostrarLogro(string titulo, string descripcion = "", Sprite icono = null, AudioClip sonidoPersonalizado = null)
    {
        if (contenedorLogro == null) return;

        if (textoTitulo != null)
            textoTitulo.text = titulo;

        if (textoDescripcion != null)
            textoDescripcion.text = descripcion;

        if (iconoLogro != null && icono != null)
            iconoLogro.sprite = icono;

        AudioClip clipAReproducir = sonidoPersonalizado != null ? sonidoPersonalizado : sonidoLogro;
        if (audioSource != null && clipAReproducir != null)
        {
            audioSource.PlayOneShot(clipAReproducir);
        }

        if (rutinaActual != null)
        {
            StopCoroutine(rutinaActual);
        }

        rutinaActual = StartCoroutine(RutinaMostrarYDesaparecer());
    }

    private IEnumerator RutinaMostrarYDesaparecer()
    {
        contenedorLogro.SetActive(true);
        yield return new WaitForSecondsRealtime(duracionVisible);
        contenedorLogro.SetActive(false);
        rutinaActual = null;
    }
}