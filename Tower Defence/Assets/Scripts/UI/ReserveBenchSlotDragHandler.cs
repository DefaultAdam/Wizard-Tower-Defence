using UnityEngine;
using UnityEngine.EventSystems;

// handles dragging a tower from an occupied bench slot to the battlefield map
public class ReserveBenchSlotDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public int slotIndex;
    public ReserveBenchUI benchUI;

    private bool isDragging = false;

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
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging)
        {
            return;
        }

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

        if (GridSelector.instance != null)
        {
            GridSelector.instance.CompleteBenchDrag(slotIndex, eventData.position);
        }

        if (benchUI != null)
        {
            benchUI.Refresh();
        }
    }

    private void OnDisable()
    {
        isDragging = false;
    }
}
