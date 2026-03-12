using UnityEngine;

public class Estrellas : MonoBehaviour
{
    // Borramos la variable estática de aquí, ahora vive en el GameManager

    private void OnTriggerEnter(Collider other)
    {
        // Comprobamos que sea el jugador
        if (other.CompareTag("Player"))
        {
            // Le decimos al GameManager que sume una moneda
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddCoin();
            }

            // Destruimos la estrella
            Destroy(gameObject);
        }
    }
}