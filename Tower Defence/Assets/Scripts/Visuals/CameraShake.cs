using UnityEngine;

// short camera shake used when an enemy reaches the fortress
public class CameraShake : MonoBehaviour
{
    private Vector3 basePosition;
    private float timer;
    private float duration;
    private float magnitude;
    private bool shaking;

    // shake the main camera
    public static void Shake(float magnitude, float duration)
    {
        Camera cam = Camera.main;

        if (cam == null)
        {
            return;
        }

        CameraShake shake = cam.GetComponent<CameraShake>();

        if (shake == null)
        {
            return;
        }

        shake.Play(magnitude, duration);
    }

    private void Play(float newMagnitude, float newDuration)
    {
        // only save the resting position once so overlapping shakes dont drift
        if (!shaking)
        {
            basePosition = transform.localPosition;
        }

        magnitude = newMagnitude;
        duration = Mathf.Max(0.05f, newDuration);
        timer = 0f;
        shaking = true;
        enabled = true;
    }

    void Update()
    {
        timer += Time.unscaledDeltaTime;

        if (timer >= duration)
        {
            transform.localPosition = basePosition;
            shaking = false;
            enabled = false;
            return;
        }

        float falloff = 1f - (timer / duration);
        Vector3 offset = Random.insideUnitSphere * magnitude * falloff;
        offset.z = 0f;
        transform.localPosition = basePosition + offset;
    }
}
