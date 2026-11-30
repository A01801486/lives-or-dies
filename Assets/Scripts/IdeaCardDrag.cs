
/*================================================================================*\
| Daniel Diaz Romero                                      | November 29th, 2026    |
|                                                                                  |
| IdeaCardDrag.cs | Class that allows the player to drag the ideas on the drawing  |
| board.                                                                           |
|                                                                                  |
\*================================================================================*/
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class IdeaCardDrag : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    public static Idea draggedIdea;

    private DisplayIdea displayIdea;
    private CanvasGroup canvasGroup;

    private Transform originalParent;
    private int originalSiblingIndex;

    private Canvas canvas;

    public static bool IsDragging = false; //Static variable to control the raycasts triggered by the drawing script

    void Awake()
    {
        displayIdea = GetComponent<DisplayIdea>();
        canvasGroup = GetComponent<CanvasGroup>();

        canvas = GetComponentInParent<Canvas>();
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Identifies the idea that is being dragged.                                   |
    |                                                                              |                                                                       |
    \*----------------------------------------------------------------------------*/
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (displayIdea == null || displayIdea.CurrentIdea == null)
        {
            Debug.LogWarning("IdeaCardDrag: No valid DisplayIdea found.");
            return;
        }

        if (canvas == null)
        {
            Debug.LogError("IdeaCardDrag: Canvas reference is missing.");
            return;
        }

        draggedIdea = displayIdea.CurrentIdea;

        IsDragging = true;

        Debug.Log("Started dragging: " + draggedIdea.ideaName);

        originalParent = transform.parent;
        originalSiblingIndex = transform.GetSiblingIndex();

        // Temporarily takes out the idea from the Layout Group.
        transform.SetParent(canvas.transform, true);

        canvasGroup.blocksRaycasts = false;
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Follows the mouse position                                                   |
    |                                                                              |                                                                       |
    \*----------------------------------------------------------------------------*/
    public void OnDrag(PointerEventData eventData)
    {
        if (draggedIdea == null)
            return;

        transform.position = eventData.position;
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Returns the card to its original position.                                   |
    |                                                                              |                                                                       |
    \*----------------------------------------------------------------------------*/
    public void OnEndDrag(PointerEventData eventData)
    {
        if (originalParent != null)
        {
            transform.SetParent(originalParent, true);
            transform.SetSiblingIndex(originalSiblingIndex);
        }

        canvasGroup.blocksRaycasts = true;

        Debug.Log("Finished dragging: " +
            (draggedIdea != null ? draggedIdea.ideaName : "Unknown"));

        draggedIdea = null;
        IsDragging = false;
    }
}
