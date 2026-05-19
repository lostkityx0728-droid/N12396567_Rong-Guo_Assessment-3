using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class ReturnGateLevelSwitch : MonoBehaviour
{
    [Header("Scene Settings")]
    public string nextLevel;

    [Header("Level Requirement")]
    public GameManager gameManager;

    [Header("UI")]
    public LevelObjectiveUI objectiveUI;
    public Text fallbackPromptText;

    [TextArea]
    public string lockedMessage = "Collect all relics, then return to this stone gate.";

    [TextArea]
    public string readyMessage = "Press F to enter the next level.";

    private bool playerInside;

    void Start()
    {
        if (gameManager == null)
        {
            GameObject managerObject = GameObject.FindGameObjectWithTag("GameManager");

            if (managerObject != null)
            {
                gameManager = managerObject.GetComponent<GameManager>();
            }
        }

        ClearPrompt();
    }

    void Update()
    {
        if (!playerInside)
        {
            return;
        }

        RefreshPrompt();

        if (PressedF() && gameManager != null && gameManager.levelComplete)
        {
            LoadNextLevel();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        playerInside = true;
        RefreshPrompt();
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        playerInside = false;
        ClearPrompt();
    }

    void RefreshPrompt()
    {
        if (gameManager != null && gameManager.levelComplete)
        {
            SetPrompt(readyMessage);
        }
        else
        {
            SetPrompt(lockedMessage);
        }
    }

    void SetPrompt(string message)
    {
        if (objectiveUI != null)
        {
            objectiveUI.SetInteractionText(message);
        }

        if (fallbackPromptText != null)
        {
            fallbackPromptText.text = message;
            fallbackPromptText.enabled = !string.IsNullOrEmpty(message);
        }
    }

    void ClearPrompt()
    {
        if (objectiveUI != null)
        {
            objectiveUI.ClearInteractionText();
        }

        if (fallbackPromptText != null)
        {
            fallbackPromptText.text = "";
            fallbackPromptText.enabled = false;
        }
    }

    void LoadNextLevel()
    {
        if (!string.IsNullOrEmpty(nextLevel))
        {
            SceneManager.LoadScene(nextLevel, LoadSceneMode.Single);
            return;
        }

        int nextBuildIndex = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextBuildIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextBuildIndex, LoadSceneMode.Single);
        }
        else
        {
            Debug.LogWarning("No next level is configured for ReturnGateLevelSwitch.");
        }
    }

    bool PressedF()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
        {
            return true;
        }
#endif

        try
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                return true;
            }
        }
        catch (System.InvalidOperationException)
        {
            return false;
        }

        return false;
    }
}
