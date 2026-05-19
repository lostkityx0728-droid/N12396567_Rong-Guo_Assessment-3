using UnityEngine;
using UnityEngine.UI;

public class ProjectInfoDisplayBoard : MonoBehaviour
{
    [Header("Board Content")]
    public string projectTitle = "IGB101 Assignment 3";
    public string groupName = "Group Demo";
    public string sceneFlow = "Scene 1 Museum -> Scene 2 Ancient Courtyard -> Scene 3 Project Room";

    [TextArea]
    public string criteriaSummary =
        "Criteria demonstrated:\n" +
        "- Third-person player controller and camera\n" +
        "- Artifact collection rules and progression logic\n" +
        "- UI feedback for collection and objectives\n" +
        "- Particle / visual effects and advanced assets\n" +
        "- ProBuilder / primitive level design work\n" +
        "- Three-scene build flow with single-scene loading\n" +
        "- Organised Unity project, build, and GitHub submission";

    [Header("Generated Board")]
    public Vector2 boardSize = new Vector2(6.5f, 3.6f);
    public Color boardColor = new Color(0.08f, 0.07f, 0.06f, 1f);
    public Color textColor = new Color(0.95f, 0.9f, 0.78f, 1f);
    public int fontSize = 34;
    public float canvasScale = 0.01f;
    public bool showTextOnBothSides = true;

    void Start()
    {
        BuildBoard();
    }

    void BuildBoard()
    {
        GameObject board = GameObject.CreatePrimitive(PrimitiveType.Cube);
        board.name = "Generated_Project_Info_Board";
        board.transform.SetParent(transform, false);
        board.transform.localPosition = Vector3.zero;
        board.transform.localRotation = Quaternion.identity;
        board.transform.localScale = new Vector3(boardSize.x, boardSize.y, 0.08f);

        Renderer boardRenderer = board.GetComponent<Renderer>();
        if (boardRenderer != null)
        {
            boardRenderer.material.color = boardColor;
        }

        CreateTextCanvas("Generated_Project_Info_Text_Front", new Vector3(0f, 0f, -0.065f), Quaternion.identity);

        if (showTextOnBothSides)
        {
            CreateTextCanvas("Generated_Project_Info_Text_Back", new Vector3(0f, 0f, 0.065f), Quaternion.Euler(0f, 180f, 0f));
        }
    }

    void CreateTextCanvas(string objectName, Vector3 localPosition, Quaternion localRotation)
    {
        GameObject canvasObject = new GameObject(objectName);
        canvasObject.transform.SetParent(transform, false);
        canvasObject.transform.localPosition = localPosition;
        canvasObject.transform.localRotation = localRotation;
        canvasObject.transform.localScale = Vector3.one * canvasScale;

        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;

        RectTransform canvasRect = canvas.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(boardSize.x / canvasScale, boardSize.y / canvasScale);

        GameObject textObject = new GameObject("ProjectInfoText");
        textObject.transform.SetParent(canvasObject.transform, false);

        Text text = textObject.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.alignment = TextAnchor.MiddleLeft;
        text.color = textColor;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Truncate;
        text.raycastTarget = false;
        text.text = BuildText();

        RectTransform textRect = text.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.05f, 0.07f);
        textRect.anchorMax = new Vector2(0.95f, 0.93f);
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        Shadow shadow = textObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.75f);
        shadow.effectDistance = new Vector2(2f, -2f);
    }

    string BuildText()
    {
        return projectTitle + "\n"
            + groupName + "\n\n"
            + "Build flow:\n"
            + sceneFlow + "\n\n"
            + criteriaSummary;
    }
}
