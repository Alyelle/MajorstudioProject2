using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class BlinkManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    float intensity = 0;
    float timer;
    bool disabled = false;


    public float maxTime = 5;
    public GameButton button;
    public Image screen;
    public Material blur;

    public UnityEvent OnEyesBurnt = new();

    void Start()
    {
        timer = maxTime;
        button.OnPress.AddListener(Reset); // Setting Button Behaviour
    }

    void Reset()
    {
        timer = maxTime;
        disabled = false;
    }

//     function easeInExpo(x: number): number {
// return x === 0 ? 0 : Math.pow(2, 10 * x - 10);

// }

    void SetIntensity(float _intensity)
    {
        if (_intensity > 1) 
        {
            OnEyesBurnt.Invoke();
            disabled = true;
            return;
        }

        intensity = _intensity;
        float x = _intensity==0? 0 : MathF.Pow(2, 10*_intensity-10);  //source: https://easings.net/#easeInExpo
        
        // There HAS to be a better way to do this... right?
        if (screen!= null) screen.color = new Color(screen.color.r, screen.color.g, screen.color.b, x);
        if (blur!= null) blur.SetFloat("_BlurAmount", x * 0.1f);
    }



    // Update is called once per frame
    void Update()
    {
        if (disabled==true) return;

        timer -= Time.deltaTime;
        SetIntensity((maxTime-timer)/maxTime);
    }
}
