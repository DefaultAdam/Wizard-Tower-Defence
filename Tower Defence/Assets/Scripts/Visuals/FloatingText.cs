using UnityEngine;
using UnityEngine.UI;

// one floating popup shown at a point in the world
public class FloatingText : MonoBehaviour
{
    private const int baseFontSize = 20; // font size for a normal popup

    private Text text;
    private RectTransform rect;
    private Vector3 worldAnchor;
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
        popup.Setup(message, colour, sizeMultiplier);
    }

    // show a popup and restart its animation
    private void Setup(string message, Color colour, float sizeMultiplier)
    {
        this.colour = colour;
        this.sizeMultiplier = sizeMultiplier;
        text.text = message;
        text.fontSize = Mathf.RoundToInt(baseFontSize * sizeMultiplier);
        gameObject.SetActive(true);
        transform.SetAsLastSibling();
    }

    void Awake()
    {
        text = GetComponent<Text>();
        rect = GetComponent<RectTransform>();
    }
}
