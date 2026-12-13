using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class Jumpscare : MonoBehaviour
{
    [SerializeField] private GameObject teacher;
    [SerializeField] private float shakeInt = 0.3f;
    [SerializeField] private string nextScene;

    public void Start()
    {
        StartCoroutine(Shake());
    }

    IEnumerator Shake()
    {

        Vector3 originalPos = teacher.transform.localPosition;
        float timer = 0f;

        while (timer < 0.75f)
        {
            float x = Random.Range(-shakeInt, shakeInt);
            float y = Random.Range(-shakeInt, shakeInt);

            teacher.transform.localPosition = originalPos + new Vector3(x, y, 0);
            timer += Time.unscaledDeltaTime;

            yield return null;
        }
        teacher.transform.localPosition = originalPos;

        SceneManager.LoadScene(nextScene);
    }
}