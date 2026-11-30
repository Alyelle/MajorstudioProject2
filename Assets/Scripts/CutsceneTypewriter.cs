using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;
public class CutsceneTy : MonoBehaviour
{
    [SerializeField] public TMP_Text dialogueText;

    [TextArea(3, 5)]
    [SerializeField] public string[] dialogue;

    [SerializeField] public float typingSpeed = 0.04f;
    [SerializeField] public string nextScene;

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
    }

    IEnumerator TypeDialogue()
    {
        Debug.Log("TypeDialogue");
        isTyping = true;
        dialogueText.text = "";

        foreach (char letter in dialogue[index])
        {
            dialogueText.text += letter;
            yield return new WaitForSecondsRealtime(typingSpeed);
        }

        isTyping = false;
    }

    public void NextDialogue()
    {
        if (isTyping)
        {
            StopCoroutine(typingCoroutine);
            dialogueText.text = dialogue[index];
            isTyping = false;
            return;
        }
        index++;

        if (index < dialogue.Length)
        {
            ShowDialogue();
        }
        else
        {
            SceneManager.LoadScene(nextScene);
        }
    }
}