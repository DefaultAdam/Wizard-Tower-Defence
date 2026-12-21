using UnityEngine;
using UnityEngine.UI;

// full screen colour flash used when the fortress takes damage
public class ScreenFlash : MonoBehaviour
{
    public static ScreenFlash instance; // scene flash reference
    public Image image; // the full screen image

    private Color colour = Color.white;
    private float timer;
    private float duration;
    private float peakAlpha;

    void Awake()
    {
        instance = this;
        enabled = false;

        if (image != null)
        {
            image.color = new Color(1f, 1f, 1f, 0f);
        }
    }

    // flash the whole screen in a colour
    public static void Flash(Color colour, float peakAlpha, float duration)
    {
        if (instance == null)
        {
            return;
        }

        instance.Play(colour, peakAlpha, duration);
    }

    private void Play(Color newColour, float newPeakAlpha, float newDuration)
    {
        colour = newColour;
        peakAlpha = newPeakAlpha;
        duration = Mathf.Max(0.01f, newDuration);
        timer = 0f;
        image.color = new Color(colour.r, colour.g, colour.b, peakAlpha);
        enabled = true;
    }

    void Update()
    {
        if (image == null)
        {
            return;
        }

        timer += Time.unscaledDeltaTime;
        float progress = Mathf.Clamp01(timer / duration);
        image.color = new Color(colour.r, colour.g, colour.b, peakAlpha * (1f - progress));

        if (progress >= 1f)
        {
            image.color = new Color(colour.r, colour.g, colour.b, 0f);
            enabled = false;
        }
    }
}
