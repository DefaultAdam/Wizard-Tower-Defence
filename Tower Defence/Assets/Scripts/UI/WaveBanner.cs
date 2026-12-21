using UnityEngine;
using UnityEngine.UI;

// shows the wave start and wave clear banners from the scene
public class WaveBanner : MonoBehaviour
{
    public static WaveBanner instance; // scene banner reference

    public CanvasGroup group; // fades the whole banner
    public Text titleText; // big wave title
    public Text subtitleText; // smaller line under it

    private const float fadeInTime = 0.2f;
    private const float holdTime = 1f;
    private const float fadeOutTime = 0.5f;

    private float timer;
    private float lifeTime;

    void Awake()
    {
        instance = this;

        if (group != null)
        {
            group.alpha = 0f;
        }

        enabled = false;
    }

    // announce the start of a wave
    public static void ShowWave(int wave, int enemyCount)
    {
        if (instance == null)
        {
            return;
        }

        instance.Play("WAVE " + wave, enemyCount + " enemies incoming", new Color(1f, 0.8f, 0.25f));
    }

    // announce that every enemy in the wave is dead
    public static void ShowCleared()
    {
        if (instance == null)
        {
            return;
        }

        instance.Play("WAVE CLEARED", "Next wave incoming", new Color(0.3f, 0.95f, 0.4f));
    }

    private void Play(string title, string subtitle, Color colour)
    {
        if (titleText == null || subtitleText == null)
        {
            return;
        }

        titleText.text = title;
        titleText.color = colour;
        subtitleText.text = subtitle;
        subtitleText.color = new Color(0.95f, 0.95f, 1f, 0.9f);

        timer = 0f;
        lifeTime = fadeInTime + holdTime + fadeOutTime;

        if (group != null)
        {
            group.alpha = 0f;
        }

        enabled = true;
    }

    // fade in hold and fade out with a small pop on the title
    void Update()
    {
        // hold the banner back until any round cutscene is done
        if (CutscenePlayer.instance != null && CutscenePlayer.instance.isPlaying)
        {
            return;
        }

        timer += Time.unscaledDeltaTime;

        float alpha;

        if (timer < fadeInTime)
        {
            alpha = timer / fadeInTime;
        }
        else if (timer < fadeInTime + holdTime)
        {
            alpha = 1f;
        }
        else
        {
            alpha = 1f - (timer - fadeInTime - holdTime) / fadeOutTime;
        }

        if (group != null)
        {
            group.alpha = Mathf.Clamp01(alpha);
        }

        if (titleText != null)
        {
            float pop = timer < 0.25f
                ? Mathf.Lerp(0.82f, 1.05f, timer / 0.25f)
                : Mathf.Lerp(1.05f, 1f, Mathf.Clamp01((timer - 0.25f) / 0.3f));
            titleText.rectTransform.localScale = Vector3.one * pop;
        }

        if (timer >= lifeTime)
        {
            if (group != null)
            {
                group.alpha = 0f;
            }

            enabled = false;
        }
    }
}
