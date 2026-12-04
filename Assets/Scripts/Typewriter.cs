using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Typewriter : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [System.Serializable]
    public struct Dialogue
    {
        [TextArea(3, 5)]
        public string text;
        public AudioClip voice;
    }

    [SerializeField] public TMP_Text dialogueText;
    [SerializeField] public AudioSource audioSrc;

    
    // [SerializeField] public Dialogue[] dial;
    private Dialogue currentDiag;

    // [SerializeField] public Dictionary[int, ]

    [SerializeField] public float typingSpeed = 0.04f;
    // [SerializeField] public string nextScene;
    [SerializeField] public bool usesAudio;

    // private int index = 0;
    private bool isTyping = false;
    private Coroutine typingCoroutine;

    // void Start()
    // {
    //     ShowDialogue();
    // }

    // void Update()
    // {

    // }

    void ShowDialogue()
    {
        typingCoroutine = StartCoroutine(TypeDialogue());

        if (usesAudio)
        {
            audioSrc.Stop();
            audioSrc.clip = currentDiag.voice;

            audioSrc.Play();
        }
        
    }

    IEnumerator TypeDialogue()
    {
        //Debug.Log("TypeDialogue");
        isTyping = true;
        dialogueText.text = "";

        foreach (char letter in currentDiag.text)
        {
            dialogueText.text += letter;
            yield return new WaitForSecondsRealtime(typingSpeed);
        }

        isTyping = false;
    }

    public void NextDialogue(Dialogue newDiag)
    {
        if (usesAudio && audioSrc.isPlaying) audioSrc.Stop();

        currentDiag = newDiag;
        
        if (isTyping)
        {
            StopCoroutine(typingCoroutine);
            
            dialogueText.text = newDiag.text;
            isTyping = false;
            return;
        }
        // index++;

        ShowDialogue();

        // if (index < dial.Length)
        // {
        //     ShowDialogue();
        // }
        // else
        // {
        //     SceneManager.LoadScene(nextScene);
        // }
    }
}
