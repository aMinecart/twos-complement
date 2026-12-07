using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }
    public static System.Random rng { get; private set; }

    public enum GameState
    {
        Playing,
        Paused,
        GameOver,
        Victory
    }

    public GameState CurrentState { get; private set; } = GameState.Playing;
    public event Action<GameState> OnGameStateChanged;
    [SerializeField] private string startingScene = "SampleScene";

    public int CurrentLevel { get; private set; } = 1;
    public static int runSeed = 0;

    public static bool explodeOnDeath { get; private set; } = false;

    [RuntimeInitializeOnLoadMethod]
    private static void Initialization()
    {
        if (FindAnyObjectByType<GameManager>() != null)
        {
            return;
        }

        GameObject parent = new() { name = "AutoSingleton" };
        instance = parent.AddComponent<GameManager>();
        DontDestroyOnLoad(parent);
    }

    private void Awake()
    {
        if (FindFirstObjectByType<GameManager>() != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        // DontDestroyOnLoad(gameObject);

        long time_val = DateTime.UtcNow.Ticks;

        runSeed = (int)(time_val ^ (time_val >> 32));
        int lvlSeed = runSeed;

        Debug.Log($"Seed: {runSeed}");

        // set up random number generator for spawns
        rng = new System.Random(runSeed);
    }

    public void SetGameState(GameState newState)
    {
        if (CurrentState == newState)
            return;

        CurrentState = newState;
        Debug.Log("Game state changed to: " + CurrentState);
        OnGameStateChanged?.Invoke(CurrentState);
    }

    public void PauseGame()
    {
        if (CurrentState != GameState.Playing)
            return;

        SetGameState(GameState.Paused);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        if (CurrentState != GameState.Paused)
            return;

        Time.timeScale = 1f;
        SetGameState(GameState.Playing);
    }

    public void GameOver()
    {
        SetGameState(GameState.GameOver);
    }

    public void WinGame()
    {
        SetGameState(GameState.Victory);
    }

    public void LoadNextLevel(string sceneName)
    {
        if(CurrentState != GameState.Playing)
            return;
        if(string.IsNullOrWhiteSpace(sceneName))
            return;

        CurrentLevel++;
        SceneManager.LoadScene(sceneName);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        CurrentLevel = 1;
        SetGameState(GameState.Playing);
        SceneManager.LoadScene(startingScene);
    }

    public void RestartGame(string sceneName)
    {
        Time.timeScale = 1f;
        CurrentLevel = 1;
        SetGameState(GameState.Playing);
        SceneManager.LoadScene(sceneName);
    }

    public void SetExplodeOnKill(bool state)
    {
        explodeOnDeath = state;
    }
}