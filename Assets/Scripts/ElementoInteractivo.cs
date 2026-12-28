using UnityEngine;
using UnityEngine.SceneManagement;

public class ElementoInteractivo : MonoBehaviour
{
    public enum TipoElemento { Trampolin, Meta }
    public TipoElemento tipo;
    public float fuerzaTrampolin = 14f;

    public Animator animator;
    public AudioSource audioSource;
    public AudioClip sonidoInteraccion;

    void OnTriggerEnter(Collider other)
    {
        JugadorCubos jugador = other.GetComponent<JugadorCubos>();
        if (jugador == null) return;

        if (audioSource && sonidoInteraccion)
        {
            audioSource.PlayOneShot(sonidoInteraccion);
        }

        if (animator != null)
        {
            animator.SetTrigger("Activar");
        }

        if (tipo == TipoElemento.Trampolin)
        {
            jugador.AplicarImpulso(fuerzaTrampolin);
        }
        else if (tipo == TipoElemento.Meta)
        {
            Debug.Log("¡Ganaste el nivel!");
            Invoke(nameof(ReiniciarNivel), 1.5f);
        }
    }

    void ReiniciarNivel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}