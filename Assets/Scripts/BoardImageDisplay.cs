
/*================================================================================*\
| Daniel Diaz Romero                                      | November 29th, 2026    |
|                                                                                  |
| BoardImageDisplay.cs | Class that displays the image of the idea on the drawing  |
| board.                                                                           |
|                                                                                  |
\*================================================================================*/

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class BoardImageDisplay : MonoBehaviour, IDropHandler
{
    [Header("Image Reference")]
    public Image artImage;

    [Header("Player Assignment")]
    public PlayerSelectionManager playerSelectionManager;
    public PlayerSelectionManager.PlayerId assignedPlayer;

    [Header("Current Idea")]
    public Idea currentIdea;

    /*--<summary>-----------------------------------------------------------------*\
    | Initializes the image display.                                               |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    void Start()
    {
        if (artImage == null)
        {
            Debug.LogError(
                "[BoardImageDisplay] Art Image is not assigned.");

            return;
        }

        artImage.enabled = false;
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Checks whether the local player owns this display.                           |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    private bool CanInteract()
    {
        if (playerSelectionManager == null)
            return false;

        if (!playerSelectionManager.HasSelectedPlayer)
            return false;

        if (assignedPlayer == PlayerSelectionManager.PlayerId.None)
            return false;

        return playerSelectionManager.selectedPlayer == assignedPlayer;
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Updates the current DrawingBoard image.                                      |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    public void SetIdea(Idea idea)
    {
        if (idea == null || artImage == null)
            return;

        currentIdea = idea;

        artImage.sprite = idea.spriteImage;
        artImage.enabled = idea.spriteImage != null;
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Detects when an idea is dropped over the DrawingBoard.                       |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    public void OnDrop(PointerEventData eventData)
    {
        if (!CanInteract() || artImage == null)
            return;

        if (eventData.pointerDrag == null)
            return;

        // Get the DisplayIdea component from the dragged card.
        DisplayIdea draggedCard =
            eventData.pointerDrag.GetComponentInParent<DisplayIdea>();

        if (draggedCard == null || draggedCard.CurrentIdea == null)
            return;

        SetIdea(draggedCard.CurrentIdea);

        Debug.Log(
            "[BoardImageDisplay] " +
            assignedPlayer + " updated their display.");
    }
}
