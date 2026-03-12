using UnityEngine;

public class VerticalPingPong : MonoBehaviour
{
    [Header("Configuración del Movimiento")]
    [Tooltip("La distancia máxima que subirá desde la posición inicial.")]
    public float moveDistance = 3f;

    [Tooltip("La velocidad a la que se mueve. Valores bajos son más lentos.")]
    public float speed = 1f;

    private Vector3 startPosition;

    void Start()
    {
        // Guardamos la posición exacta donde colocamos el objeto en la escena
        startPosition = transform.position;
    }

    void Update()
    {
        // Calculamos el valor de PingPong entre 0 y la distancia máxima
        // Usamos Time.time * speed para controlar la velocidad del ciclo
        float newY = Mathf.PingPong(Time.time * speed, moveDistance);

        // Creamos la nueva posición manteniendo X y Z iguales, pero cambiando Y
        // La Y será la posición inicial + el valor calculado de PingPong
        Vector3 targetPosition = new Vector3(startPosition.x, startPosition.y + newY, startPosition.z);

        // Aplicamos la nueva posición al objeto
        transform.position = targetPosition;
    }

    // Opcional: Dibuja una línea visual en el editor para ver el rango de movimiento
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 endPosition = transform.position + Vector3.up * moveDistance;
        Gizmos.DrawLine(transform.position, endPosition);
        Gizmos.DrawWireSphere(endPosition, 0.2f);
    }
}