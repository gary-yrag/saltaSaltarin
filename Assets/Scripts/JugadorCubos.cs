using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))]
public class JugadorCubos : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 6f;
    public float fuerzaSalto = 8f;
    public float gravedad = -20f;
    public Transform camara;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip sonidoSalto;
    public AudioClip sonidoPerder;

    private CharacterController controller;
    private Vector3 velocidadVertical;
    private bool juegoTerminado = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (juegoTerminado) return;

        bool estaEnSuelo = controller.isGrounded;
        if (estaEnSuelo && velocidadVertical.y < 0)
        {
            velocidadVertical.y = -2f;
        }

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        // Movimiento relativo a la cámara orbital
        Vector3 adelante = camara ? camara.forward : transform.forward;
        Vector3 derecha = camara ? camara.right : transform.right;
        adelante.y = 0f;
        derecha.y = 0f;
        adelante.Normalize();
        derecha.Normalize();

        Vector3 direccion = (adelante * v + derecha * h).normalized;
        controller.Move(direccion * velocidad * Time.deltaTime);

        // Girar el personaje hacia donde camina
        if (direccion.magnitude > 0.1f)
        {
            transform.forward = direccion;
        }

        // Salto
        if (estaEnSuelo && Input.GetButtonDown("Jump"))
        {
            velocidadVertical.y = fuerzaSalto;
            if (audioSource && sonidoSalto) audioSource.PlayOneShot(sonidoSalto);
        }

        velocidadVertical.y += gravedad * Time.deltaTime;
        controller.Move(velocidadVertical * Time.deltaTime);

        // Si se cae de la plataforma, pierde
        if (transform.position.y < -5f)
        {
            PerderNivel();
        }
    }

    // Método para el trampolín interactivo (similar al AplicarImpulso de clase)
    public void AplicarImpulso(float fuerza)
    {
        velocidadVertical.y = fuerza;
    }

    public void PerderNivel()
    {
        if (juegoTerminado) return;
        juegoTerminado = true;
        if (audioSource && sonidoPerder) audioSource.PlayOneShot(sonidoPerder);
        Invoke(nameof(ReiniciarEscena), 1.0f);
    }

    void ReiniciarEscena()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}