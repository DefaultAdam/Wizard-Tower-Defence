using UnityEngine;
using UnityEngine.UI;

// builds + updates tutorial instruction banner at top of the screen
public class TutorialUI : MonoBehaviour
{
    private Font font;
    private Text titleText;
    private Text bodyText;

    void Awake()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        BuildTutorialBanner();
    }

    public void ShowTutorialStep(string title, string body)
    {
        titleText.text = title;
        bodyText.text = body;
    }

    void BuildTutorialBanner()
    {
        GameObject canvasObj = new GameObject("Tutorial Banner Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObj.transform.SetParent(transform, false);
        Canvas canvas = canvasObj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;

        CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        GameObject panel = new GameObject("Tutorial Banner", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvasObj.transform, false);
        panel.GetComponent<Image>().color = new Color(0.07f, 0.11f, 0.165f, 0.925f);

        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.50f, 1.00f);
        rect.anchorMax = new Vector2(0.50f, 1.00f);
        rect.pivot = new Vector2(0.50f, 1.00f);
        rect.anchoredPosition = new Vector2(0.01f, -16.00f);
        rect.sizeDelta = new Vector2(820.00f, 145.00f);

        titleText = CreateStepText(panel.transform, "Title", 27, new Vector2(-90f, 44.5f), new Vector2(600f, 37.5f), new Color(1f, 0.83f, 0.33f));
        bodyText = CreateStepText(panel.transform, "Body", 20, new Vector2(-90f, -18.5f), new Vector2(600f, 77.5f), Color.white);
    }

    Text CreateStepText(Transform parent, string label, int size, Vector2 pos, Vector2 bounds, Color colour)
    {
        GameObject obj = new GameObject(label, typeof(RectTransform), typeof(Text));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchoredPosition = pos;
        rect.sizeDelta = bounds;

        Text text = obj.GetComponent<Text>();
        text.font = font;
        text.text = label;
        text.fontSize = size;
        text.alignment = TextAnchor.MiddleLeft;
        text.color = colour;
        text.raycastTarget = false;
        return text;
    }
}
