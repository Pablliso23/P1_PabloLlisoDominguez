using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para cambiar de escena

public class Meta : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // 1. (Opcional) Si quieres guardar el dato antes de cambiar de escena
            int estrellasFinales = GameManager.Instance.GetCoins();
            Debug.Log("Ganaste con " + estrellasFinales + " estrellas");

            // 2. Cargar la escena de Victoria
            // Asegúrate de que la escena se llame exactamente "Victory" en tu proyecto
            SceneManager.LoadScene("Victory");
        }
    }
}