using UnityEngine;
using UnityEngine.EventSystems;

// handles dragging a tower from an occupied bench slot to the battlefield map
public class ReserveBenchSlotDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    public int slotIndex;
    public ReserveBenchUI benchUI;

    private static GameObject dragGhost;
    private static RectTransform ghostRect;
    private static Canvas rootCanvas;
    private bool isDragging = false;

    private void Awake()
    {
        if (rootCanvas == null)
        {
            rootCanvas = GetComponentInParent<Canvas>();
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        if (benchUI != null && benchUI.isSelectingFusion)
        {
            return;
        }

        if (ReserveBench.instance == null || !ReserveBench.instance.IsSlotOccupied(slotIndex))
        {
            return;
        }

        isDragging = true;
        if (GridSelector.instance != null)
        {
            GridSelector.instance.StartBenchDrag(slotIndex);
        }

        CreateDragGhost(eventData.position);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging)
        {
            return;
        }

        UpdateGhostPosition(eventData.position);

        if (GridSelector.instance != null)
        {
            GridSelector.instance.UpdateBenchDrag(eventData.position);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isDragging)
        {
            return;
        }

        isDragging = false;
        DestroyDragGhost();

        if (GridSelector.instance != null)
        {
            GridSelector.instance.CompleteBenchDrag(slotIndex, eventData.position);
        }

        if (benchUI != null)
        {
            benchUI.Refresh();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isDragging)
        {
            return;
        }

        if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (benchUI != null && benchUI.isSelectingFusion)
            {
                benchUI.CancelFusionSelection();
            }
            else if (GridSelector.instance != null)
            {
                GridSelector.instance.CancelPlacement();
            }
            return;
        }

        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (benchUI != null)
            {
                benchUI.OnSlotActionButtonClicked(slotIndex);
            }
        }
    }

    // creates a subtle sleek cursor badge without any massive solid box
    private void CreateDragGhost(Vector2 screenPosition)
    {
        DestroyDragGhost();

        if (rootCanvas == null)
        {
            rootCanvas = GetComponentInParent<Canvas>();
        }

        dragGhost = new GameObject("BenchDragGhost");
        dragGhost.transform.SetParent(rootCanvas.transform, false);

        ghostRect = dragGhost.AddComponent<RectTransform>();
        ghostRect.sizeDelta = new Vector2(100f, 26f);
        ghostRect.pivot = new Vector2(0.5f, 0.5f);

        CanvasGroup cg = dragGhost.AddComponent<CanvasGroup>();
        cg.alpha = 0.85f;
        cg.blocksRaycasts = false;

        UnityEngine.UI.Image img = dragGhost.AddComponent<UnityEngine.UI.Image>();
        img.raycastTarget = false;

        Color badgeColor = new Color(0.1f, 0.12f, 0.16f, 0.8f);
        Color textColor = Color.white;
        if (ReserveBench.instance != null && ReserveBench.instance.IsSlotOccupied(slotIndex))
        {
            BenchUnit unit = ReserveBench.instance.slots[slotIndex];
            if (SkillTree.instance != null)
            {
                textColor = SkillTree.instance.GetBranchColour(unit.branch);
            }
        }
        img.color = badgeColor;

        GameObject textObj = new GameObject("GhostText");
        textObj.transform.SetParent(dragGhost.transform, false);
        RectTransform textRt = textObj.AddComponent<RectTransform>();
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.sizeDelta = Vector2.zero;

        UnityEngine.UI.Text txt = textObj.AddComponent<UnityEngine.UI.Text>();
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = 11;
        txt.fontStyle = FontStyle.Bold;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = textColor;
        txt.raycastTarget = false;

        if (ReserveBench.instance != null && ReserveBench.instance.IsSlotOccupied(slotIndex))
        {
            txt.text = ReserveBench.instance.slots[slotIndex].GetTroopName();
        }

        UpdateGhostPosition(screenPosition);
    }

    private void UpdateGhostPosition(Vector2 screenPosition)
    {
        if (ghostRect != null)
        {
            // slight offset so it floats above the cursor and doesn't obscure the 3d tile highlight
            ghostRect.position = screenPosition + new Vector2(0f, 32f);
        }
    }

    private void DestroyDragGhost()
    {
        if (dragGhost != null)
        {
            Destroy(dragGhost);
            dragGhost = null;
            ghostRect = null;
        }
    }

    private void OnDisable()
    {
        DestroyDragGhost();
        isDragging = false;
    }
}
