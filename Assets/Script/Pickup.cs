using UnityEngine;

public class Pickup : MonoBehaviour
{
    private GameManager gameManager;
    private bool collected = false;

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
        if (collected)
        {
            return;
        }

        if (otherObject.CompareTag("Player"))
        {
            collected = true;

            if (gameManager != null)
            {
                gameManager.AddPickup();
            }

            Destroy(gameObject);
        }
    }
}