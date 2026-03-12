using UnityEngine;

public class RotateObject : MonoBehaviour
{
    [Header("Configuración de Rotación")]
    [Tooltip("Velocidad de rotación en grados por segundo para cada eje.")]
    public Vector3 rotationSpeed = new Vector3(0, 100f, 0); // Gira sobre el eje Y por defecto

    [Tooltip("¿Usar el tiempo local o el tiempo global? (Normalmente, local está bien).")]
    public bool useUnscaledTime = false;

    void Update()
    {
        // Calculamos la rotación este frame basada en el tiempo transcurrido
        float deltaTime = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        Vector3 rotationThisFrame = rotationSpeed * deltaTime;

        // Aplicamos la rotación al objeto
        // Usamos Space.Self para que gire sobre sus propios ejes locales
        transform.Rotate(rotationThisFrame, Space.Self);
    }
}