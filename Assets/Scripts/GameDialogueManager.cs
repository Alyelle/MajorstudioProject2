using UnityEngine;

public class GameDialogueManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Typewriter.Dialogue startDiag;
    public Typewriter.Dialogue correctDiag;
    public Typewriter.Dialogue incorrectDiag;
    public Typewriter typewriter;
    void Start()
    {
        typewriter.NextDialogue(startDiag);
    }

    public void CorrectAnswer()
    {
        typewriter.NextDialogue(correctDiag);
    }

    public void IncorrectAnswer()
    {
        typewriter.NextDialogue(incorrectDiag);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
