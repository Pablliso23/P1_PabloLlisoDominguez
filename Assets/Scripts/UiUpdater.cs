using UnityEngine;
using TMPro;

public class UIUpdater : MonoBehaviour
{
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI livesText;

    void Update()
    {
        // Si el GameManager existe, leemos los datos directamente cada segundo
        if (GameManager.Instance != null)
        {
            if (coinsText != null)
                coinsText.text = "Monedas: " + GameManager.Instance.GetCoins();

            if (livesText != null)
                livesText.text = "Vidas: " + GameManager.Instance.GetLives();
        }
        else
        {
            // Si sale esto en consola, el problema es que el GameManager no está en la escena
            Debug.LogWarning("Buscando GameManager...");
        }
    }
}