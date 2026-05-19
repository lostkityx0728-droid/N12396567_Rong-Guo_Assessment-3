using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerMovement : MonoBehaviour{

    public Animator anim;

    public float rotSpeed = 10;

    [Header("Scene 1 UI")]
    public bool showScene1ControlHints = true;
    public string scene1ControlHint = "Controls: W Move | A/D Turn | Shift Run | E Wave | Space Jump | F Open Door";

    // Start is called before the first frame update
    void Start(){
        CreateScene1ControlHint();
    }

    // Update is called once per frame
    void Update(){

        ForwardMovement();

        Turning();

        Actions();

        Jump();
    }

    private void ForwardMovement(){
        if(IsForwardHeld()){
            anim.SetBool("Walking", true);
            if (IsRunHeld()){
                anim.SetBool("Running", true);
            } else{
                anim.SetBool("Running", false);
            }
        } else {
            anim.SetBool("Walking", false);
            anim.SetBool("Running", false);
        }
    }

    private void Turning(){
        if (IsTurnLeftHeld()) {
            transform.Rotate(0, -rotSpeed * 15 * Time.deltaTime, 0, Space.World);
            anim.SetBool("Turn Left", true);
        } else if (IsTurnRightHeld()) {
            transform.Rotate(0, rotSpeed * 15 * Time.deltaTime, 0, Space.World);
            anim.SetBool("Turn Right", true);
        } else {
            anim.SetBool("Turn Left", false);
            anim.SetBool("Turn Right", false);
        }
    }

    private void Actions(){
        anim.SetBool("Waving", IsWaveHeld());
    }

    private void Jump(){
        if (WasJumpPressed()){
            anim.SetTrigger("Jump");
        }
    }

    private void CreateScene1ControlHint(){
        if (!showScene1ControlHints || SceneManager.GetActiveScene().name != "Scene_01_Museum"){
            return;
        }

        if (GameObject.Find("Scene1_ControlHintCanvas_Auto") != null){
            return;
        }

        GameObject canvasObject = new GameObject("Scene1_ControlHintCanvas_Auto");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 90;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject textObject = new GameObject("Scene1_ControlHintText");
        textObject.transform.SetParent(canvasObject.transform, false);

        Text hintText = textObject.AddComponent<Text>();
        hintText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        hintText.fontSize = 30;
        hintText.alignment = TextAnchor.LowerLeft;
        hintText.color = Color.white;
        hintText.raycastTarget = false;
        hintText.text = scene1ControlHint;

        RectTransform rectTransform = hintText.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0f, 0f);
        rectTransform.anchorMax = new Vector2(0f, 0f);
        rectTransform.pivot = new Vector2(0f, 0f);
        rectTransform.anchoredPosition = new Vector2(32f, 32f);
        rectTransform.sizeDelta = new Vector2(1350f, 70f);

        Shadow shadow = textObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.8f);
        shadow.effectDistance = new Vector2(2f, -2f);
    }

    private bool IsForwardHeld(){
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.wKey.isPressed){
            return true;
        }
#endif
        return LegacyGetKey(KeyCode.W);
    }

    private bool IsRunHeld(){
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && (Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed)){
            return true;
        }
#endif
        return LegacyGetKey(KeyCode.LeftShift) || LegacyGetKey(KeyCode.RightShift);
    }

    private bool IsTurnLeftHeld(){
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.aKey.isPressed){
            return true;
        }
#endif
        return LegacyGetKey(KeyCode.A);
    }

    private bool IsTurnRightHeld(){
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.dKey.isPressed){
            return true;
        }
#endif
        return LegacyGetKey(KeyCode.D);
    }

    private bool IsWaveHeld(){
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.eKey.isPressed){
            return true;
        }
#endif
        return LegacyGetKey(KeyCode.E);
    }

    private bool WasJumpPressed(){
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame){
            return true;
        }
#endif
        return LegacyGetKeyDown(KeyCode.Space);
    }

    private bool LegacyGetKey(KeyCode key){
        try{
            return Input.GetKey(key);
        }
        catch (System.InvalidOperationException){
            return false;
        }
    }

    private bool LegacyGetKeyDown(KeyCode key){
        try{
            return Input.GetKeyDown(key);
        }
        catch (System.InvalidOperationException){
            return false;
        }
    }
}
