using UnityEngine;

public class UIManager : MonoBehaviour
{
    // 🧭 SINGLETON (permite acceder a UIManager desde cualquier script)
    public static UIManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); // opcional: mantiene el UI entre escenas
    }

    // Referencias a los paneles
    [Header("Paneles del Canvas")]
    public GameObject mainMenuPanel;
    public GameObject inGameHUDPanel;
    public GameObject pauseMenuPanel;
    public GameObject victoryPanel;  // ⚡ Añadido
    public GameObject lossPanel;     // ⚡ Añadido

    // Estado actual
    private enum UIState { MainMenu, InGame, Paused }
    private UIState currentState;

    private void Start()
    {
        ShowMainMenu();
    }

    // --- Métodos principales ---
    public void ShowMainMenu()
    {
        currentState = UIState.MainMenu;

        mainMenuPanel.SetActive(true);
        inGameHUDPanel.SetActive(false);
        pauseMenuPanel.SetActive(false);
        if (victoryPanel) victoryPanel.SetActive(false);
        if (lossPanel) lossPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    public void StartGame()
    {
        currentState = UIState.InGame;

        mainMenuPanel.SetActive(false);
        inGameHUDPanel.SetActive(true);
        pauseMenuPanel.SetActive(false);
        if (victoryPanel) victoryPanel.SetActive(false);
        if (lossPanel) lossPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    public void PauseGame()
    {
        if (currentState == UIState.InGame)
        {
            currentState = UIState.Paused;

            mainMenuPanel.SetActive(false);
            inGameHUDPanel.SetActive(false);
            pauseMenuPanel.SetActive(true);

            Time.timeScale = 0f;
        }
    }

    public void ResumeGame()
    {
        currentState = UIState.InGame;

        mainMenuPanel.SetActive(false);
        inGameHUDPanel.SetActive(true);
        pauseMenuPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    public void ExitGame()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (currentState == UIState.InGame)
                PauseGame();
            else if (currentState == UIState.Paused)
                ResumeGame();
        }
    }

    // 🏆 Panel de Victoria
    public void ShowVictoryPanel()
    {
        Debug.Log("🏆 Mostrando panel de victoria");
        if (victoryPanel)
        {
            victoryPanel.SetActive(true);
            inGameHUDPanel.SetActive(false);
            pauseMenuPanel.SetActive(false);
        }
    }

    // 💀 Panel de Derrota
    public void ShowLossPanel()
    {
        Debug.Log("💀 Mostrando panel de derrota");
        if (lossPanel)
        {
            lossPanel.SetActive(true);
            inGameHUDPanel.SetActive(false);
            pauseMenuPanel.SetActive(false);
        }
    }
}
