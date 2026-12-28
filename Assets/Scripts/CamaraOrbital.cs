using UnityEngine;

public class CamaraOrbital : MonoBehaviour
{
    public Transform objetivo;
    public float distancia = 8f;
    public float sensibilidad = 3f;
    public float alturaOffset = 2f;

    private float rotX = 20f;
    private float rotY = 0f;

    void LateUpdate()
    {
        if (objetivo == null) return;

        rotY += Input.GetAxis("Mouse X") * sensibilidad;
        rotX -= Input.GetAxis("Mouse Y") * sensibilidad;
        rotX = Mathf.Clamp(rotX, -10f, 60f);

        Quaternion rotacion = Quaternion.Euler(rotX, rotY, 0);
        Vector3 posicion = objetivo.position + Vector3.up * alturaOffset - (rotacion * Vector3.forward * distancia);

        transform.position = posicion;
        transform.LookAt(objetivo.position + Vector3.up * alturaOffset);
    }
}