using UnityEngine;

public class BolaPeligro : MonoBehaviour
{
    public float velocidad = 6f;
    public float tiempoVida = 10f;
    private Vector3 direccionFija;

    void Start()
    {
        // Busca al jugador SOLO al nacer para apuntarle una única vez
        JugadorCubos scriptJugador = FindFirstObjectByType<JugadorCubos>();
        if (scriptJugador != null)
        {
            Vector3 destino = new Vector3(scriptJugador.transform.position.x, transform.position.y, scriptJugador.transform.position.z);
            direccionFija = (destino - transform.position).normalized;
        }
        else
        {
            direccionFija = Vector3.back;
        }

        Destroy(gameObject, tiempoVida);
    }

    void Update()
    {
        // Avanza en línea recta hacia el punto donde estabas al aparecer
        transform.position += direccionFija * velocidad * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        JugadorCubos scriptJugador = other.GetComponent<JugadorCubos>();
        if (scriptJugador != null)
        {
            scriptJugador.PerderNivel();
        }
    }
}