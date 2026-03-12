using UnityEngine;
using System; // Necesario para usar Action
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // 1. Singleton: Permite que cualquier script acceda con GameManager.Instance
    public static GameManager Instance { get; private set; }

    [Header("Configuración Inicial")]
    [SerializeField] private int initialLives = 3;

    // 2. Variables privadas
    private int coins = 0;
    private int lives;

    // 3. Eventos (Actions): La UI se suscribirá a estos
    public event Action OnCoinsChanged;
    public event Action OnLivesChanged;

    private void Awake()
    {
        // Lógica del Singleton
        if (Instance == null)
        {
            Instance = this;
            // Opcional: Descomenta la línea de abajo si quieres que el GM no se destruya al cambiar de escena
            // DontDestroyOnLoad(gameObject); 
            lives = initialLives;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // --- MÉTODOS PÚBLICOS PARA MONEDAS ---

    public void AddCoin()
    {
        coins++;
        // Lanzamos el evento para avisar a la UI
        OnCoinsChanged?.Invoke();
    }

    public int GetCoins() => coins;

    // --- MÉTODOS PÚBLICOS PARA VIDAS ---

    public void LoseLife()
    {
        lives--;
        OnLivesChanged?.Invoke();

        if (lives <= 0)
        {
            GameOver();
        }
        else
        {
            // Buscamos al jugador en la escena y le pedimos que haga Respawn
            PlayerController player = FindFirstObjectByType<PlayerController>();
            if (player != null)
            {
                player.Respawn();
            }
        }
    }

    public int GetLives() => lives;

    private void GameOver()
    {
        // Si pierde todas las vidas, reiniciamos el nivel actual
        // Según la práctica, esto reinicia las monedas
        coins = 0;
        lives = initialLives;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}