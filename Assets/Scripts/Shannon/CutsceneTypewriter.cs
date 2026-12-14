using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;
public class CutsceneTy : MonoBehaviour
{
    [System.Serializable]
    public struct Dialogue
    {
        [TextArea(3, 5)]
        public string text;
        public AudioClip voice;
    }

    [SerializeField] public TMP_Text dialogueText;
    [SerializeField] public AudioSource audioSrc;

    
    [SerializeField] public Dialogue[] dial;

    [SerializeField] public float typingSpeed = 0.04f;
    [SerializeField] public string nextScene;
    [SerializeField] bool toMenu = false;

    private int index = 0;
    private bool isTyping;
    private Coroutine typingCoroutine;

    void Start()
    {
        ShowDialogue();
    }

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Debug.Log("next");
            NextDialogue();

        }
    }

    void ShowDialogue()
    {
        typingCoroutine = StartCoroutine(TypeDialogue());

        audioSrc.Stop();
        audioSrc.clip = dial[index].voice;

        audioSrc.Play();
    }

    IEnumerator TypeDialogue()
    {
        //Debug.Log("TypeDialogue");
        isTyping = true;
        dialogueText.text = "";

        foreach (char letter in dial[index].text)
        {
            dialogueText.text += letter;
            yield return new WaitForSecondsRealtime(typingSpeed);
        }

        isTyping = false;
    }

    public void NextDialogue()
    {
        audioSrc.Stop();

        if (isTyping)
        {
            StopCoroutine(typingCoroutine);
            dialogueText.text = dial[index].text;
            isTyping = false;
            return;
        }
        index++;

        if (index < dial.Length)
        {
            ShowDialogue();
        }
        else
        {
            // BAD BAD BAD
            if (toMenu) Global.sceneManager.ToMenu();
            else Global.sceneManager.ToNextLevel();
        }
    }
}