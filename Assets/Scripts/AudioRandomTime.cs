using UnityEngine;

public class AudioRandomTime : MonoBehaviour
{
    public AudioSource audioSource;

    void Start()
    {
        // Set a random start point in seconds
        audioSource.time = Random.Range(0f, audioSource.clip.length);
        audioSource.Play();
    }
}
