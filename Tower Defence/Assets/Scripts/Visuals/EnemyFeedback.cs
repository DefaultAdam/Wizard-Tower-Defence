using UnityEngine;

// per enemy feedback with a small health bar above the enemy
public class EnemyFeedback : MonoBehaviour
{
    private const float barLift = 1f; // how high the bar floats above the enemy
    private const float barCameraOffset = 0.12f; // pulls the bar toward the camera so it never clips

    public GameObject healthBarPrefab; // bar prefab copied for each enemy

    private Health health;

    private GameObject barRoot;
    private Transform barFill;
    private Renderer barFillRenderer;
    private bool barVisible;

    void Awake()
    {
        health = GetComponent<Health>();
        MakeHealthBar();
    }

    void Start()
    {
        UpdateHealthBar();
    }

    void OnDestroy()
    {
        if (barRoot != null)
        {
            Destroy(barRoot);
        }
    }

    void Update()
    {
        UpdateHealthBar();
    }

    // copy the health bar prefab and keep its fill part for updates
    private void MakeHealthBar()
    {
        if (healthBarPrefab == null)
        {
            return;
        }

        barRoot = Instantiate(healthBarPrefab, transform.position, Quaternion.identity);
        barRoot.name = "Enemy Health Bar";

        Transform fill = barRoot.transform.Find("Fill");

        if (fill != null)
        {
            barFill = fill;
            barFillRenderer = fill.GetComponent<Renderer>();
        }

        barRoot.SetActive(false);
    }

    private void UpdateHealthBar()
    {
        if (barRoot == null || barFill == null || health == null)
        {
            return;
        }

        bool shouldShow = health.currentHealth < health.maxHealth && health.currentHealth > 0f;

        if (shouldShow != barVisible)
        {
            barVisible = shouldShow;
            barRoot.SetActive(shouldShow);
        }

        if (!shouldShow)
        {
            return;
        }

        float fraction = Mathf.Clamp01(health.currentHealth / Mathf.Max(1f, health.maxHealth));
        float width = 0.9f;

        barFill.localScale = new Vector3(width * fraction, 0.078f, 1f);
        barFill.localPosition = new Vector3(-(width * (1f - fraction)) * 0.5f, 0f, -0.01f);

        Color fillColour = fraction > 0.5f
            ? Color.Lerp(new Color(0.95f, 0.85f, 0.2f), new Color(0.3f, 0.95f, 0.35f), (fraction - 0.5f) * 2f)
            : Color.Lerp(new Color(0.95f, 0.2f, 0.2f), new Color(0.95f, 0.85f, 0.2f), fraction * 2f);

        MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();
        propertyBlock.Clear();
        propertyBlock.SetColor("_Color", fillColour);
        barFillRenderer.SetPropertyBlock(propertyBlock);
    }

    // keep the health bar upright and pulled toward the camera
    void LateUpdate()
    {
        if (!barVisible || barRoot == null)
        {
            return;
        }

        Camera cam = Camera.main;

        if (cam == null)
        {
            return;
        }

        Vector3 anchor = transform.position + Vector3.up * barLift;
        Vector3 toCamera = cam.transform.position - anchor;
        barRoot.transform.position = anchor + toCamera.normalized * barCameraOffset;
        barRoot.transform.rotation = cam.transform.rotation;
    }
}
