using UnityEngine;
using UnityEngine.InputSystem;

public class GlitchyImage : MonoBehaviour
{
    [Header("Visuals")]
    [Tooltip("The parent of the text and image.")]
    [SerializeField] private RectTransform visuals;

    [Header("Exponential Random Time")]
    [SerializeField] private float meanGlitchDuration = 0.15f;
    [SerializeField] private float maxTime = 2f;

    [Header("Glitch Count")]
    [SerializeField] private int minCount = 2;
    [SerializeField] private int maxCount = 6;
    private int count;

    [Header("Visual Displacement")]
    [Tooltip("Displacement is proportional to time, such that displacement = this * time.")]
    [SerializeField] private float displacementPerSecond = 100f;
    [SerializeField] private float maxDisplacement = 100f;

    [Header("Debugging")]
    [SerializeField] private bool pressGtoGlitch = false;

    [Header("Frequency")]
    [SerializeField] private bool constantGlitch = false;
    [SerializeField] private float frequency = 5;
    [SerializeField] private float frequencyError = 2;


    

    private float timer;
    private float glitchDuration;
    private bool isGlitching;
    private Vector2 originalVisualsPosition;

    private void Awake()
    {
        originalVisualsPosition = visuals.anchoredPosition;
    }

    private void Update()
    {
        // Press G to Glitch
        // Right now, nothing can interrupt it
        if (isGlitching ||
            (pressGtoGlitch && Keyboard.current != null && Keyboard.current.gKey.wasPressedThisFrame))
        {
            Glitch();
        }

        else if (constantGlitch)
        {
            timer -= Time.deltaTime;
            if (timer <= 0) Glitch();
        }
    }

    public void Glitch()
    {
        // If not glitching, start a new glitch sequence
        if (!isGlitching)
        {
            // Reset Variables
            timer = 0f;

            // Calculate count
            count = Mathf.Max(2, Random.Range(minCount, maxCount));
            isGlitching = true;
        }
        // If glitching, continue the glitch sequence
        else
        {
            // Follow the calculated duration and count
            timer = Mathf.Max(0f, timer - Time.deltaTime);
            if (timer > 0f)
            {
                return;
            }

            count--;
            if (count <= 1)
            {
                count = 0;
                isGlitching = false;
                visuals.anchoredPosition = originalVisualsPosition;

                // timeout for next glitch
                timer = Random.Range(frequency-frequencyError, frequency+frequencyError);
                return;
            }
        }

        // Calculate RandomExpGlitchDuration
        glitchDuration = Mathf.Clamp(
            -meanGlitchDuration * Mathf.Log(1f - Random.value),
            0.01f,
            maxTime);
        // Inverse exponential distribution: -mean * ln(1 - random value).
        timer = glitchDuration;

        // Calculate Random Direction
        Vector2 direction = Random.insideUnitCircle.normalized;

        // Calculate Displacement based on Glitch Duration
        float distance = Mathf.Min(glitchDuration * displacementPerSecond, maxDisplacement);

        // Apply Displacement
        visuals.anchoredPosition = direction * distance;
    }
}
