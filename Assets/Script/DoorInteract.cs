using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class DoorInteract : MonoBehaviour
{
    public float interactDistance = 10f;
    public Transform player;
    public Animation doorAnimation;

    private bool opened = false;

    void Update()
    {
        if (player == null)
        {
            Debug.Log("Player is not assigned.");
            return;
        }

        if (doorAnimation == null)
        {
            Debug.Log("Door Animation is not assigned.");
            return;
        }

        float distance = Vector3.Distance(player.position, transform.position);

        if (distance <= interactDistance)
        {
            Debug.Log("Player is near the door. Press F.");

            if (PressedF() && !opened)
            {
                Debug.Log("F pressed. Door animation plays.");

                doorAnimation.Play();
                opened = true;
            }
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
