using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public bool IsPaused { get; private set; }
    public bool IsGameOver { get; private set; }

    public event Action GameStarted;
    public event Action<bool> GameEnded;
    public event Action<bool> PauseChanged;

    /**
     * AI Generated
     */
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
            return;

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