using UnityEngine;

// per enemy feedback with hit flash and a small health bar above the enemy
public class EnemyFeedback : MonoBehaviour
{
    private const float flashTime = 0.08f; // how long the white hit flash lasts
    private const float punchTime = 0.1f; // how long the scale punch lasts
    private const float punchScale = 0.1f; // how much bigger a hit makes the enemy
    private const float damageNumberInterval = 0.2f; // rate limit for damage numbers
    private const float barLift = 1f; // how high the bar floats above the enemy
    private const float barCameraOffset = 0.12f; // pulls the bar toward the camera so it never clips

    public GameObject healthBarPrefab; // bar prefab copied for each enemy

    private Health health;
    private Renderer[] renderers;
    private MaterialPropertyBlock propertyBlock;
    private Vector3 baseScale;
    private Color enemyColour = Color.white;

    private float flashTimer;
    private float punchTimer;
    private float pendingDamage;
    private float damageNumberTimer;

    private GameObject barRoot;
    private Transform barFill;
    private Renderer barFillRenderer;
    private bool barVisible;

    void Awake()
    {
        health = GetComponent<Health>();
        renderers = GetComponentsInChildren<Renderer>();
        propertyBlock = new MaterialPropertyBlock();
        baseScale = transform.localScale;
        CacheEnemyColour();
        MakeHealthBar();
    }

    void Start()
    {
        if (health != null && health.onDamaged != null)
        {
            health.onDamaged.AddListener(OnDamaged);
        }

        UpdateHealthBar();
    }

    void OnDestroy()
    {
        if (health != null && health.onDamaged != null)
        {
            health.onDamaged.RemoveListener(OnDamaged);
        }

        if (barRoot != null)
        {
            Destroy(barRoot);
        }
    }

    // any hit flashes and punches the enemy and queues a damage number
    private void OnDamaged()
    {
        if (health == null)
        {
            return;
        }

        flashTimer = flashTime;
        punchTimer = punchTime;
        ApplyFlash();

        pendingDamage += health.lastDamage;

        if (damageNumberTimer <= 0f)
        {
            FlushDamageNumber();
        }
    }

    void Update()
    {
        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;

            if (flashTimer <= 0f)
            {
                ClearFlash();
            }
        }

        if (punchTimer > 0f)
        {
            punchTimer -= Time.deltaTime;
            float strength = Mathf.Clamp01(punchTimer / punchTime);
            transform.localScale = baseScale * (1f + punchScale * strength);
        }
        else if (transform.localScale != baseScale)
        {
            transform.localScale = baseScale;
        }

        if (damageNumberTimer > 0f)
        {
            damageNumberTimer -= Time.deltaTime;

            if (damageNumberTimer <= 0f && pendingDamage > 0f)
            {
                FlushDamageNumber();
            }
        }

        UpdateHealthBar();
    }

    // shows the damage number in red and bigger on a killing blow
    private void FlushDamageNumber()
    {
        float damage = pendingDamage;
        pendingDamage = 0f;
        damageNumberTimer = damageNumberInterval;

        if (damage <= 0f)
        {
            return;
        }

        bool lethal = health != null && health.currentHealth <= 0f;
        Color colour = lethal ? new Color(1f, 0.3f, 0.2f) : new Color(1f, 0.42f, 0.32f);
        string message = Mathf.RoundToInt(damage).ToString();

        FloatingText.SpawnWorld(transform.position + Vector3.up * barLift, message, colour, lethal ? 1.1f : 0.85f);
    }

    private void ApplyFlash()
    {
        if (renderers == null)
        {
            return;
        }

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null)
            {
                continue;
            }

            // only brighten part way so the hit reads without washing the enemy out
            propertyBlock.Clear();
            propertyBlock.SetColor("_Color", Color.Lerp(enemyColour, Color.white, 0.55f));
            renderers[i].SetPropertyBlock(propertyBlock);
        }
    }

    private void ClearFlash()
    {
        if (renderers == null)
        {
            return;
        }

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null)
            {
                continue;
            }

            propertyBlock.Clear();
            renderers[i].SetPropertyBlock(propertyBlock);
        }
    }

    // take the death burst colour from the enemy material
    private void CacheEnemyColour()
    {
        if (renderers != null)
        {
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null && renderers[i].sharedMaterial != null)
                {
                    enemyColour = renderers[i].sharedMaterial.color;
                    return;
                }
            }
        }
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
