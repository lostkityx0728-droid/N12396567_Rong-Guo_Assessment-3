using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Player Reference")]
    public GameObject player;

    [Header("Pickup Logic")]
    public int currentPickups = 0;
    public int maxPickups = 3;
    public bool levelComplete = false;

    [Header("UI")]
    public Text pickupCounterText;

    [Header("Audio Samples")]
    public AudioSource[] audioSources;
    public float audioProximity = 5f;

    void Start()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }
    }

    void Update()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }

        LevelCompleteCheck();
        UpdateGUI();
        PlayAudioSamples();
    }

    void LevelCompleteCheck()
    {
        if (currentPickups >= maxPickups)
        {
            levelComplete = true;
        }
        else
        {
            levelComplete = false;
        }
    }

    public void AddPickup()
    {
        currentPickups += 1;
        LevelCompleteCheck();
    }

    void UpdateGUI()
    {
        if (pickupCounterText != null)
        {
            pickupCounterText.text = "Pickups: " + currentPickups + "/" + maxPickups;
        }
    }

    void PlayAudioSamples()
    {
        if (player == null || audioSources == null)
        {
            return;
        }

        for (int i = 0; i < audioSources.Length; i++)
        {
            if (audioSources[i] == null)
            {
                continue;
            }

            float distance = Vector3.Distance(
                player.transform.position,
                audioSources[i].transform.position
            );

            if (distance <= audioProximity)
            {
                if (!audioSources[i].isPlaying)
                {
                    audioSources[i].Play();
                }
            }
        }
    }
}
