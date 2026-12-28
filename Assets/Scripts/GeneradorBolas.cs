using UnityEngine;

public class GeneradorBolas : MonoBehaviour
{
    public GameObject prefabBola;
    public float intervaloInicial = 2.5f;
    public float intervaloMinimo = 0.6f;
    public float velocidadInicial = 8f;
    public float aumentoVelocidadPorSegundo = 0.5f;
    public float anchoPista = 6f;

    private float temporizador;
    private float intervaloActual;
    private float velocidadActual;

    void Start()
    {
        intervaloActual = intervaloInicial;
        velocidadActual = velocidadInicial;
        temporizador = intervaloActual;
    }

    void Update()
    {
        // Aumentar dificultad con el tiempo
        velocidadActual += aumentoVelocidadPorSegundo * Time.deltaTime;
        intervaloActual = Mathf.Max(intervaloMinimo, intervaloInicial - (Time.timeSinceLevelLoad * 0.05f));

        temporizador -= Time.deltaTime;
        if (temporizador <= 0f)
        {
            GenerarBola();
            temporizador = intervaloActual;
        }
    }

    void GenerarBola()
    {
        if (prefabBola == null) return;

        float xAleatorio = Random.Range(-anchoPista / 2f, anchoPista / 2f);
        Vector3 pos = transform.position + new Vector3(xAleatorio, 0.5f, 0f);
        GameObject bola = Instantiate(prefabBola, pos, Quaternion.identity);

        BolaPeligro script = bola.GetComponent<BolaPeligro>();
        if (script != null)
        {
            script.velocidad = velocidadActual;
        }
    }
}