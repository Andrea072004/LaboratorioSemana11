using UnityEngine;
using System.Collections;

/// <summary>
/// GameManager controla el flujo general del juego.
/// Aplica el patrón Singleton para asegurar una única instancia global.
/// </summary>
public class GameManager : MonoBehaviour
{
    // 1️⃣ Singleton (una sola instancia accesible globalmente)
    public static GameManager Instance { get; private set; }

    // 2️⃣ Estados posibles del juego
    public enum GameState
    {
        MainMenu,
        Playing,
        Victory,
        Loss
    }

    public GameState currentState;

    // 3️⃣ Se ejecuta al iniciar
    private void Awake()
    {
        // Verifica si ya hay un GameManager
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // destruye duplicados
            return;
        }

        Instance = this; // define esta como la instancia global
        DontDestroyOnLoad(gameObject); // evita que se destruya al cambiar de escena
    }

    // 🧭 PASO 6: Escuchar evento global del objetivo
    private void OnEnable()
    {
        // Suscribe el GameManager al evento global cuando se activa
        GameEvents.OnObjectiveActivated += OnObjectiveActivated;
    }

    private void OnDisable()
    {
        // Se desuscribe al desactivar el objeto (buena práctica)
        GameEvents.OnObjectiveActivated -= OnObjectiveActivated;
    }

    private void OnObjectiveActivated()
    {
        Debug.Log("📡 Evento recibido: objetivo activado");
        ChangeState(GameState.Victory);
    }

    private void Start()
    {
        ChangeState(GameState.MainMenu); // estado inicial
    }

    // 4️⃣ Método para cambiar el estado del juego
    public void ChangeState(GameState newState)
    {
        currentState = newState;
        Debug.Log("Estado del juego cambiado a: " + currentState);

        switch (currentState)
        {
            case GameState.Victory:
                StartCoroutine(VictorySequence());
                break;

            case GameState.Loss:
                StartCoroutine(LossSequence());
                break;
        }
    }

    // 5️⃣ Corrutina de victoria
    private IEnumerator VictorySequence()
    {
        Debug.Log("🎉 Secuencia de victoria iniciada...");
        yield return new WaitForSeconds(2f);
        UIManager.Instance.ShowVictoryPanel();
    }

    // 6️⃣ Corrutina de derrota
    private IEnumerator LossSequence()
    {
        Debug.Log("💀 Secuencia de derrota iniciada...");
        yield return new WaitForSeconds(2f);
        UIManager.Instance.ShowLossPanel();
    }
}
