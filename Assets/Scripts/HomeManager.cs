using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;


// This class handles the matching textboxes. Then messages the game manager if everything is filled.
// IMPORTANT: All TextboxHomes should be children of this component.
public class HomeManager : MonoBehaviour
{
    List<TextboxHome> textboxHomes = new();

    public UnityEvent onAllHomesMatching = new();

    [SerializeField] private AudioSource audioSource;
    public AudioClip correctSFX;
    public AudioClip incorrectSFX;

    void Start()
    {
        textboxHomes = transform.GetComponentsInChildren<TextboxHome>().ToList();
    }

    public void OnMatch()
    {
        // There HAS to be a way to reduce this code to one line.
        bool allMatching = true;
        foreach(TextboxHome textboxHome in textboxHomes )
        {
            if (!textboxHome.CheckMatch())
            {
                allMatching = false;
            }
        }
        if (!allMatching) 
        {
            audioSource.PlayOneShot(incorrectSFX);
        }
        else 
        {
            // Play at the start of every scene instead
            // AudioSource.PlayClipAtPoint(correctSFX, transform.position);
            onAllHomesMatching.Invoke();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
