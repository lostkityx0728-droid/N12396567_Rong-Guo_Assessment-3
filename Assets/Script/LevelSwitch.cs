using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSwitch : MonoBehaviour
{
    private GameManager gameManager;

    [Header("Scene Settings")]
    public string nextLevel;

    void Start()
    {
        GameObject managerObject = GameObject.FindGameObjectWithTag("GameManager");

        if (managerObject != null)
        {
            gameManager = managerObject.GetComponent<GameManager>();
        }
    }

    void OnTriggerEnter(Collider otherObject)
    {
        if (otherObject.CompareTag("Player"))
        {
            if (gameManager != null && gameManager.levelComplete)
            {
                if (nextLevel != "")
                {
                    SceneManager.LoadScene(nextLevel, LoadSceneMode.Single);
                }
                else
                {
                    int nextBuildIndex = SceneManager.GetActiveScene().buildIndex + 1;

                    if (nextBuildIndex < SceneManager.sceneCountInBuildSettings)
                    {
                        SceneManager.LoadScene(nextBuildIndex, LoadSceneMode.Single);
                    }
                    else
                    {
                        Debug.LogWarning("No next level is configured for LevelSwitch.");
                    }
                }
            }
        }
    }
}
