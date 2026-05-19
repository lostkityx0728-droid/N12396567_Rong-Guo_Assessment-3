using UnityEngine;
using UnityEngine.UI;

public class LevelObjectiveUI : MonoBehaviour
{
    public GameManager gameManager;
    public Text objectiveText;
    public Text interactionText;

    [TextArea]
    public string startMessage = "Objective:\nCollect 3 relics, then return to the stone gate at the starting point.";

    [TextArea]
    public string completeMessage = "Objective Complete:\nAll relics collected. Return to the stone gate.";

    void Start()
    {
        ClearInteractionText();
        UpdateObjectiveText();
    }

    void Update()
    {
        UpdateObjectiveText();
    }

    void UpdateObjectiveText()
    {
        if (gameManager == null || objectiveText == null)
        {
            return;
        }

        if (gameManager.levelComplete)
        {
            objectiveText.text = completeMessage + "\nRelics: "
                + gameManager.currentPickups + "/" + gameManager.maxPickups;
        }
        else
        {
            objectiveText.text = startMessage + "\nRelics: " 
                + gameManager.currentPickups + "/" + gameManager.maxPickups;
        }
    }

    public void SetInteractionText(string message)
    {
        if (interactionText != null)
        {
            interactionText.text = message;
            interactionText.enabled = !string.IsNullOrEmpty(message);
        }
    }

    public void ClearInteractionText()
    {
        SetInteractionText("");
    }
}
