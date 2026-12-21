using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// builds + updates tutorial instruction banner at top of the screen
public class TutorialUI : MonoBehaviour
{
    public string menuSceneName = "MainMenu";

    private Font font;
    private Text titleText;
    private Text bodyText;
    private Button nextStepButton;

    void Awake()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        BuildTutorialBanner();
    }

    public void ShowTutorialStep(string title, string body, bool showNextStep)
    {
        titleText.text = title;
        bodyText.text = body;
        nextStepButton.gameObject.SetActive(showNextStep);
    }

    public void SetNextAction(UnityAction action)
    {
        nextStepButton.onClick.RemoveAllListeners();
        nextStepButton.onClick.AddListener(action);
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

        CreateBannerButton(panel.transform, "Menu", new Vector2(324f, 37f), new Vector2(127f, 41f), new Color(0.385f, 0.375f, 0.385f), ReturnToMainMenu);
        nextStepButton = CreateBannerButton(panel.transform, "Next", new Vector2(325f, -26.5f), new Vector2(130f, 48.5f), new Color(0.205f, 0.655f, 0.355f), null);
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

    Button CreateBannerButton(Transform parent, string label, Vector2 pos, Vector2 size, Color colour, UnityAction onClick)
    {
        GameObject obj = new GameObject(label + "Button", typeof(RectTransform), typeof(Image), typeof(Button));
        obj.transform.SetParent(parent, false);

        RectTransform rectang = obj.GetComponent<RectTransform>();
        rectang.anchoredPosition = pos;
        rectang.sizeDelta = size;
        obj.GetComponent<Image>().color = colour;

        Button button = obj.GetComponent<Button>();
        if (onClick != null)
        {
            button.onClick.AddListener(onClick);
        }

        Text text = CreateStepText(obj.transform, label, 23, Vector2.zero, size, Color.white);
        text.alignment = TextAnchor.MiddleCenter;
        return button;
    }

    void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }
}
