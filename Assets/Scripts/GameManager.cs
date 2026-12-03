using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public bool IsPaused { get; private set; }
    public bool IsGameOver { get; private set; }

    /// Levé quand la partie démarre (bouton Start).
    public event Action GameStarted;
    /// Levé une seule fois quand la partie se termine. Paramètre : true = victoire, false = défaite.
    public event Action<bool> GameEnded;
    /// Levé quand l'état de pause change. Paramètre : true = en pause.
    public event Action<bool> PauseChanged;

    // Appelé par Unity avant le chargement de la première scène :
    // garantit qu'un GameManager existe, quelle que soit la scène lancée.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null)
            return;

        new GameObject(nameof(GameManager)).AddComponent<GameManager>();
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        SetPaused(true);
        DontDestroyOnLoad(gameObject);
    }

    public void StartGame()
    {
        IsGameOver = false;
        SetPaused(false);
        GameStarted?.Invoke();
    }

    public void EndGame(bool win)
    {
        if (IsGameOver)
            return; // évite de terminer deux fois (ex. deux projectiles le même frame)

        IsGameOver = true;
        SetPaused(true);
        GameEnded?.Invoke(win);
    }

    public void SetPaused(bool paused)
    {
        if (IsPaused == paused && Time.timeScale == (paused ? 0f : 1f))
            return;

        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
        PauseChanged?.Invoke(paused);
    }

    public void Restart() => LoadScene(SceneManager.GetActiveScene().name);

    public void LoadScene(string sceneName)
    {
        IsGameOver = false;
        SetPaused(false);
        SceneManager.LoadScene(sceneName);
    }
}