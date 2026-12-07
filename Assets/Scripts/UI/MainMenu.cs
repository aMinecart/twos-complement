using UnityEngine;
using System.Collections; 
using UnityEngine.InputSystem; 
using UnityEngine.SceneManagement; 

#if UNITY_EDITOR
using UnityEditor; 
#endif

public class MainMenu : MonoBehaviour
{
    [Header("Scenes")]
    [SerializeField] private string levelScene = "Level 1"; //CHANGE TO THE FIRST LEVEL SCENE!!!!

    [Header("fade")]
    [SerializeField] private CanvasGroup fadeGroup; 
    [SerializeField] private float fadeTime = 0.6f; 

    private bool loading; 
    private void Start()
    {
        //arriving from a paused game or death screen -> 
        Time.timeScale = 1f; 
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (GameManager.instance != null)
            GameManager.instance.SetGameState(GameManager.GameState.Playing);

        if (fadeGroup != null)
        {
            fadeGroup.alpha = 1f;
            StartCoroutine(Fade(1f, 0f));
        }
    }

    private void Update()
    {
        if (loading || Keyboard.current == null) return;

        if (Keyboard.current.pKey.wasPressedThisFrame) PlayGame();
        else if (Keyboard.current.qKey.wasPressedThisFrame) QuitGame();
    }

    public void PlayGame()
    {
        if (loading) return;
        loading = true;
        StartCoroutine(StartRun());
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#endif
    }

    public void GoMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

     private IEnumerator StartRun()
    {
        if (fadeGroup != null)
            yield return Fade(0f, 1f);

        //restartGame resets timeScale, level counter and game state, then loads the scene
        if (GameManager.instance != null)
            GameManager.instance.RestartGame(levelScene);
        else
            SceneManager.LoadScene(levelScene);
    }
    private IEnumerator Fade(float from, float to)
    {
        fadeGroup.blocksRaycasts = true;
        float t = 0f;
        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;
            fadeGroup.alpha = Mathf.Lerp(from, to, t / fadeTime);
            yield return null;
        }
        fadeGroup.alpha = to;
        fadeGroup.blocksRaycasts = to > 0.5f;
    }
}
