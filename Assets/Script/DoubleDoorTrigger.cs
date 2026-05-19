using UnityEngine;
using UnityEngine.UI;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class DoubleDoorTrigger : MonoBehaviour
{
    [Header("Door Pivots")]
    public Transform leftDoorPivot;
    public Transform rightDoorPivot;

    [Header("Open Settings")]
    public float leftOpenAngle = 90f;
    public float rightOpenAngle = -90f;
    public float openSpeed = 180f;

    [Header("Condition")]
    public bool requireLevelComplete = true;

    [Header("UI Prompt")]
    public Text promptText;
    public bool createPromptAutomatically = true;
    public string readyPrompt = "\u6309 F \u5f00\u95e8";
    public string lockedPrompt = "\u5148\u6536\u96c6\u5b8c\u6240\u6709\u7269\u54c1\uff0c\u518d\u56de\u6765\u5f00\u95e8";

    private Quaternion leftClosedRotation;
    private Quaternion rightClosedRotation;
    private Quaternion leftOpenRotation;
    private Quaternion rightOpenRotation;

    private bool playerInside;
    private bool opened;

    private GameManager gameManager;

    void Awake()
    {
        NormalizePromptStrings();

        if (promptText == null && createPromptAutomatically)
        {
            promptText = DoorPromptCanvas.GetOrCreatePromptText();
        }

        ClearPrompt();
    }

    void Start()
    {
        if (leftDoorPivot != null)
        {
            leftClosedRotation = leftDoorPivot.localRotation;
            leftOpenRotation = leftClosedRotation * Quaternion.Euler(0f, leftOpenAngle, 0f);
        }

        if (rightDoorPivot != null)
        {
            rightClosedRotation = rightDoorPivot.localRotation;
            rightOpenRotation = rightClosedRotation * Quaternion.Euler(0f, rightOpenAngle, 0f);
        }

        ResolveGameManager();

        Debug.Log("DoubleDoorTrigger is ready.");
    }

    void Update()
    {
        if (playerInside && !opened)
        {
            ResolveGameManager();
            RefreshPrompt();
        }

        if (playerInside && PressedF())
        {
            ResolveGameManager();

            if (!requireLevelComplete || (gameManager != null && gameManager.levelComplete))
            {
                opened = true;
                ClearPrompt();
                Debug.Log("Door opened.");
            }
            else
            {
                RefreshPrompt();
                Debug.Log("Pickups are not complete.");
            }
        }

        RotateDoors();
    }

    void RotateDoors()
    {
        if (leftDoorPivot != null)
        {
            Quaternion target = opened ? leftOpenRotation : leftClosedRotation;
            leftDoorPivot.localRotation = Quaternion.RotateTowards(
                leftDoorPivot.localRotation,
                target,
                openSpeed * Time.deltaTime
            );
        }

        if (rightDoorPivot != null)
        {
            Quaternion target = opened ? rightOpenRotation : rightClosedRotation;
            rightDoorPivot.localRotation = Quaternion.RotateTowards(
                rightDoorPivot.localRotation,
                target,
                openSpeed * Time.deltaTime
            );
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

    void ResolveGameManager()
    {
        if (gameManager != null)
        {
            return;
        }

        GameObject managerObject = GameObject.FindGameObjectWithTag("GameManager");

        if (managerObject != null)
        {
            gameManager = managerObject.GetComponent<GameManager>();
        }

        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
            RefreshPrompt();
            Debug.Log("Player entered door trigger zone.");
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
            RefreshPrompt();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
            ClearPrompt();
            Debug.Log("Player left door trigger zone.");
        }
    }

    void RefreshPrompt()
    {
        if (opened)
        {
            ClearPrompt();
            return;
        }

        if (!requireLevelComplete || (gameManager != null && gameManager.levelComplete))
        {
            SetPrompt(readyPrompt);
        }
        else
        {
            SetPrompt(lockedPrompt);
        }
    }

    void SetPrompt(string message)
    {
        if (promptText == null)
        {
            return;
        }

        promptText.text = message;
        promptText.enabled = !string.IsNullOrEmpty(message);
    }

    void ClearPrompt()
    {
        SetPrompt("");
    }

    void NormalizePromptStrings()
    {
        if (string.IsNullOrEmpty(readyPrompt) || readyPrompt.Contains("\u93b8") || readyPrompt.Contains("\ufffd"))
        {
            readyPrompt = "\u6309 F \u5f00\u95e8";
        }

        if (string.IsNullOrEmpty(lockedPrompt) || lockedPrompt.Contains("\u934f") || lockedPrompt.Contains("\ufffd"))
        {
            lockedPrompt = "\u5148\u6536\u96c6\u5b8c\u6240\u6709\u7269\u54c1\uff0c\u518d\u56de\u6765\u5f00\u95e8";
        }
    }

    private static class DoorPromptCanvas
    {
        private static Text promptText;

        public static Text GetOrCreatePromptText()
        {
            if (promptText != null)
            {
                return promptText;
            }

            GameObject canvasObject = new GameObject("DoorPromptCanvas_Auto");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            canvasObject.AddComponent<GraphicRaycaster>();

            GameObject textObject = new GameObject("DoorPromptText");
            textObject.transform.SetParent(canvasObject.transform, false);

            promptText = textObject.AddComponent<Text>();
            promptText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            promptText.fontSize = 44;
            promptText.alignment = TextAnchor.MiddleCenter;
            promptText.color = Color.white;
            promptText.raycastTarget = false;
            promptText.supportRichText = true;

            RectTransform rectTransform = promptText.GetComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0.5f, 0f);
            rectTransform.anchorMax = new Vector2(0.5f, 0f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = new Vector2(0f, 140f);
            rectTransform.sizeDelta = new Vector2(1100f, 100f);

            Shadow shadow = textObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
            shadow.effectDistance = new Vector2(3f, -3f);

            promptText.enabled = false;
            return promptText;
        }
    }
}
