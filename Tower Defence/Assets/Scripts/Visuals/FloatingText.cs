using UnityEngine;
using UnityEngine.UI;

// one floating popup that rises and fades away
public class FloatingText : MonoBehaviour
{
    private const float lifetime = 0.75f; // seconds each popup lives
    private const float riseDistance = 80f; // how far it drifts up the screen
    private const int baseFontSize = 20; // font size for a normal popup

    private Text text;
    private RectTransform rect;
    private Vector3 worldAnchor;
    private Vector2 screenAnchor;
    private bool useWorldAnchor;
    private float timer;
    private Color colour;
    private float sizeMultiplier = 1f;

    // spawn text that follows a world position
    public static void SpawnWorld(Vector3 position, string message, Color colour, float sizeMultiplier = 1f)
    {
        if (FloatingTextPool.instance == null)
        {
            return;
        }

        FloatingText popup = FloatingTextPool.instance.GetPopup();

        if (popup == null)
        {
            return;
        }

        popup.worldAnchor = position;
        popup.useWorldAnchor = true;
        popup.Setup(message, colour, sizeMultiplier);
    }

    // spawn text at a fixed screen point
    public static void SpawnScreen(Vector2 position, string message, Color colour, float sizeMultiplier = 1f)
    {
        if (FloatingTextPool.instance == null)
        {
            return;
        }

        FloatingText popup = FloatingTextPool.instance.GetPopup();

        if (popup == null)
        {
            return;
        }

        popup.screenAnchor = position;
        popup.useWorldAnchor = false;
        popup.Setup(message, colour, sizeMultiplier);
    }

    // show a popup and restart its animation
    private void Setup(string message, Color colour, float sizeMultiplier)
    {
        this.colour = colour;
        this.sizeMultiplier = sizeMultiplier;
        timer = 0f;
        text.text = message;
        text.fontSize = Mathf.RoundToInt(baseFontSize * sizeMultiplier);
        gameObject.SetActive(true);
        transform.SetAsLastSibling();
    }

    // animate the rise the fade and the pop in
    void Update()
    {
        if (text == null)
        {
            return;
        }

        timer += Time.unscaledDeltaTime;

        if (timer >= lifetime)
        {
            gameObject.SetActive(false);
            return;
        }

        float progress = Mathf.Clamp01(timer / lifetime);

        // quick pop in then settle
        float pop = progress < 0.12f ? Mathf.Lerp(0.7f, 1f, progress / 0.12f) : 1f;
        rect.localScale = Vector3.one * pop;

        Color faded = colour;
        faded.a = 1f - Mathf.Clamp01((progress - 0.55f) / 0.45f);
        text.color = faded;

        Vector2 anchor = GetScreenAnchor();
        float rise = progress * riseDistance;

        // keep popups on screen so they never get cut off in a corner
        float x = Mathf.Clamp(anchor.x, 60f, Screen.width - 60f);
        float y = Mathf.Clamp(anchor.y + rise, 40f, Screen.height - 40f);
        rect.position = new Vector3(x, y, 0f);
    }

    // current screen point of the popup anchor
    private Vector2 GetScreenAnchor()
    {
        if (!useWorldAnchor)
        {
            return screenAnchor;
        }

        Camera mainCamera = Camera.main;

        if (mainCamera == null)
        {
            return screenAnchor;
        }

        Vector3 screenPoint = mainCamera.WorldToScreenPoint(worldAnchor);
        return new Vector2(screenPoint.x, screenPoint.y);
    }

    void Awake()
    {
        text = GetComponent<Text>();
        rect = GetComponent<RectTransform>();
    }
}
