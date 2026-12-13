using UnityEngine;

// holds a pool of floating text popups for the scene
public class FloatingTextPool : MonoBehaviour
{
    public static FloatingTextPool instance; // scene pool reference
    public FloatingText popupPrefab; // popup prefab to copy
    public int poolSize = 24; // how many popups are made at the start

    private FloatingText[] popups;
    private int nextPopup = 0;

    void Awake()
    {
        instance = this;
        popups = new FloatingText[poolSize];

        for (int i = 0; i < poolSize; i++)
        {
            FloatingText popup = Instantiate(popupPrefab, transform);
            popup.gameObject.SetActive(false);
            popups[i] = popup;
        }
    }

    // returns a free popup or reuses the oldest one
    public FloatingText GetPopup()
    {
        for (int i = 0; i < popups.Length; i++)
        {
            if (!popups[i].gameObject.activeSelf)
            {
                return popups[i];
            }
        }

        FloatingText reuse = popups[nextPopup];
        nextPopup = (nextPopup + 1) % popups.Length;
        return reuse;
    }
}
