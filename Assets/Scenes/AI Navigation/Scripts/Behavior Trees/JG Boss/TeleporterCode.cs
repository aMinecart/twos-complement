using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TeleporterCode : MonoBehaviour
{
    public GameObject interactUI;
    public String nextSceneName;

    [Header("Final Level")]
    [SerializeField] private bool isFinalExit = false;

    private bool canSwapScene = false;
    private InputAction interactAction;

    void OnTriggerEnter(Collider other)
    {
        if(!enabled) return;

        if(other.gameObject.tag == "Player")
        {
            Debug.Log("here");
            interactUI.SetActive(true);
            canSwapScene = true;
        }
    }

    private void OnEnable()
    {
        // Only the final exit uses the player's input directly
        if (!isFinalExit)
            return;

        PlayerInput playerInput = null;

        if (PlayerReference.Instance != null)
        {
            playerInput = PlayerReference.Instance
                .GetComponent<PlayerInput>();
        }

        if (playerInput == null)
        {
            Debug.LogWarning("Rocket could not find player input.");
            return;
        }

        interactAction = playerInput.actions.FindAction("Player/Interact");

        if (interactAction != null)
        {
            interactAction.performed += HandleInteract;
        }
        else
        {
            Debug.LogWarning("Interact action not found.");
        }
    }

    private void OnDisable()
    {
        if (!isFinalExit)
            return;

        if (interactAction != null)
        {
            interactAction.performed -= HandleInteract;
            interactAction = null;
        }

        canSwapScene = false;

        if (interactUI != null)
            interactUI.SetActive(false);
    }

    private void HandleInteract(InputAction.CallbackContext context)
    {
        OnInteract();
    }

    void OnTriggerExit(Collider other)
    {
        if(!enabled) return;
        
        if (other.gameObject.tag == "Player")
        {
            interactUI.SetActive(false);
            canSwapScene = false;
        }
    }

    public void OnInteract()
    {
        if(!enabled) return;

        if (canSwapScene)
        {
            // Final exit ends the run instead of loading another level
            if (isFinalExit)
            {
                if (GameManager.instance == null ||
                    GameManager.instance.CurrentState != GameManager.GameState.Playing)
                    return;

                canSwapScene = false;

                if (interactUI != null)
                    interactUI.SetActive(false);

                GameManager.instance.WinGame();

                Debug.Log("Player escaped. Victory!");

                // Load victory screen if it is available
                if (!string.IsNullOrWhiteSpace(nextSceneName) &&
                    Application.CanStreamedLevelBeLoaded(nextSceneName))
                {
                    Time.timeScale = 1f;

                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;

                    SceneManager.LoadScene(nextSceneName);
                }
                else
                {
                    Debug.LogWarning("Victory screen is not available yet.");
                }

                return;
            }

            Debug.Log("swap scene");
            try
            {
                SceneManager.LoadScene(nextSceneName);
            }
            catch(Exception e)
            {
                Debug.Log("Scene does not exist. Please check boss code scene name grahh");
            }
        }
    }
}
