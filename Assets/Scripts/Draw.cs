/*================================================================================*\
| Daniel Diaz Romero                                      | November 29th, 2026    |
|                                                                                  |
| Draw.cs | 3D Drawing System with Input System and Color Selection.               |
|                                                                                  |
\*================================================================================*/

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class Draw : MonoBehaviour
{
     //======================= DECLARATION VARIABLES =======================//
    #region MAIN REFERENCES
    [Header("Camera")]
    public Camera cam;

    [Header("Board References")]
    public Transform topLeftCorner;
    public Transform bottomRightCorner;
    public Transform point;

    [Header("Drawing Material")]
    public Material material;
    #endregion

    #region DRAWING SETTINGS
    [Header("Texture Resolution")]
    public int totalXPixels = 1024;
    public int totalYPixels = 1024;

    [Header("Brush Settings")]
    public int brushSize = 4;
    public Color brushColor = Color.black;

    public bool useInterpolation = true;

    [Header("Raycast Settings")]
    public float maxRayDistance = 100f;

    // Select the layer containing the board collider.
    public LayerMask boardLayer = ~0;
    #endregion

    #region TEXTURE VARIABLES
    public Texture2D generatedTexture;

    Color[] colorMap;

    int xPixel = 0;
    int yPixel = 0;
    #endregion

    #region INTERPOLATION VARIABLES
    bool pressedLastFrame = false;

    int lastX = 0;
    int lastY = 0;
    #endregion

    //========================= CODE ARCHITECURE ============================//
    #region INITIALIZATION     
    /*--<summary>-----------------------------------------------------------------*\
    | Initializes the drawing system. Creates the texture, initializes the color   |
    | array, assigns the texture to the material and clears the board.             |
    |--<returns>-------------------------------------------------------------------|
    | void                                                                         |
    \*----------------------------------------------------------------------------*/
    private void Start()
    {
        // Validate the main references.
        if (cam == null || material == null ||
            topLeftCorner == null || bottomRightCorner == null)
        {
            Debug.LogError("Draw: Missing references in the Inspector.");
            enabled = false;
            return;
        }

        // Create the array that stores every pixel color.
        colorMap = new Color[totalXPixels * totalYPixels];

        // Create the dynamic texture.
        generatedTexture = new Texture2D(
            totalXPixels,
            totalYPixels,
            TextureFormat.RGBA32,
            false
        );

        // Prevent pixel blurring.
        generatedTexture.filterMode = FilterMode.Point;

        // Assign the texture to the board material.
        material.SetTexture("_BaseMap", generatedTexture);

        // Initialize the board with white pixels.
        ResetColor();
    }
    # endregion

    #region INPUT SYSTEM
    /*--<summary>-----------------------------------------------------------------*\
    | Checks whether the left mouse button is pressed. If the mouse is over a UI   |
    | elemet, drawing is disabled. Otherwise, the mouse is processed by            |
    | CalculatePixel().                                                            |
    |--<returns>-------------------------------------------------------------------|
    | void                                                                         |
    \*----------------------------------------------------------------------------*/
    private void Update()
    {
        if (Mouse.current == null)
            return;
        
        // Prevent drawing while dragging an Idea card
        if (IdeaCardDrag.IsDragging)
        {
            pressedLastFrame = false;
            return;
        }

        // Existing UI detection.
        // Check if the mouse is interacting with the Canvas.
        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
        {
            pressedLastFrame = false;
            return;
        }

        // Draw while the left mouse button is held.
        if (Mouse.current.leftButton.isPressed)
        {
            CalculatePixel();
        }
        else
        {
            // Reset interpolation when the mouse is released.
            pressedLastFrame = false;
        }
    }
    #endregion

    #region POSITION CALCULATION
    /*--<summary>-----------------------------------------------------------------*\
    | Converts the mouse screen position into a 3D ray. Uses Physics.Raycast to    |
    | detect the board. If the ray hits the board, its local coordinates are       |
    | converted into texture pixel coordinates.                                    |
    |--<returns>-------------------------------------------------------------------|
    | void                                                                         |
    \*----------------------------------------------------------------------------*/
    void CalculatePixel()
    {
        // Get the current mouse position.
        Vector2 mousePosition = Mouse.current.position.ReadValue();

        // Create a ray from the camera through the mouse cursor.
        Ray ray = cam.ScreenPointToRay(mousePosition);

        RaycastHit hit;

        // Detect the board using its collider and assigned layer.
        if (Physics.Raycast(ray, out hit, maxRayDistance, boardLayer))
        {
            // Update the cursor point, if assigned.
            if (point != null)
                point.position = hit.point;

            // Get the coordinate reference shared by both corners.
            Transform referenceFrame = topLeftCorner.parent;

            // Convert the hit position into the corners' local space.
            Vector3 localHitPoint = referenceFrame != null
                ? referenceFrame.InverseTransformPoint(hit.point)
                : hit.point;

            // Calculate normalized coordinates between both corners.
            float normalizedX = Mathf.InverseLerp(
                topLeftCorner.localPosition.x,
                bottomRightCorner.localPosition.x,
                localHitPoint.x
            );

            float normalizedY = Mathf.InverseLerp(
                topLeftCorner.localPosition.y,
                bottomRightCorner.localPosition.y,
                localHitPoint.y
            );

            // Convert normalized coordinates into texture pixels.
            xPixel = Mathf.Clamp(
                Mathf.RoundToInt(normalizedX * (totalXPixels - 1)),
                0,
                totalXPixels - 1
            );

            yPixel = Mathf.Clamp(
                Mathf.RoundToInt(normalizedY * (totalYPixels - 1)),
                0,
                totalYPixels - 1
            );

            // Paint the calculated pixel.
            ChangePixelsAroundPoint();
        }
        else
        {
            // Reset interpolation if the ray misses the board.
            pressedLastFrame = false;
        }
    }
    #endregion

    #region PIXEL INTERPOLATION
    /*--<summary>-----------------------------------------------------------------*\
    | Paints the current mouse position. If Interpolation is enabled, calculates   |
    | intermediate points between the previous and current mouse positions.        |
    | This prevents gaps when moving the mouse quickly.                            |
    |--<returns>-------------------------------------------------------------------|
    | void                                                                         |
    \*----------------------------------------------------------------------------*/
    void ChangePixelsAroundPoint()
    {
        if (useInterpolation &&
            pressedLastFrame &&
            (lastX != xPixel || lastY != yPixel))
        {
            // Calculate the distance between the two positions.
            int dist = Mathf.RoundToInt(
                Mathf.Sqrt(
                    (xPixel - lastX) * (xPixel - lastX) +
                    (yPixel - lastY) * (yPixel - lastY)
                )
            );

            // Draw intermediate points along the movement.
            for (int i = 1; i <= dist; i++)
            {
                int interpolatedX =
                    (i * xPixel + (dist - i) * lastX) / dist;

                int interpolatedY =
                    (i * yPixel + (dist - i) * lastY) / dist;

                DrawBrush(interpolatedX, interpolatedY);
            }
        }
        else
        {
            // Draw directly if there is no previous position.
            DrawBrush(xPixel, yPixel);
        }

        // Store the current position for the next frame.
        pressedLastFrame = true;

        lastX = xPixel;
        lastY = yPixel;

        // Update the board texture.
        SetTexture();
    }
    #endregion

    #region BRUSH DRAWING
    /*--<summary>-----------------------------------------------------------------*\
    | Colors the pixels around the curremt mouse position.                         |
    | brushSize determines the brush radious && brushcolor the selected color.     |
    | The brush is restricted to the texture boundaries.                           |
    |--<returns>-------------------------------------------------------------------|
    | void                                                                         |
    \*----------------------------------------------------------------------------*/
    void DrawBrush(int xPix, int yPix)
    {
        // Ensure the brush has a valid size.
        int size = Mathf.Max(1, brushSize);

        // Calculate the brush boundaries.
        int minX = Mathf.Max(0, xPix - size + 1);
        int minY = Mathf.Max(0, yPix - size + 1);

        int maxX = Mathf.Min(totalXPixels - 1, xPix + size - 1);
        int maxY = Mathf.Min(totalYPixels - 1, yPix + size - 1);

        // Iterate through the pixels inside the brush boundaries.
        for (int x = minX; x <= maxX; x++)
        {
            for (int y = minY; y <= maxY; y++)
            {
                // Check if the pixel belongs to the circular brush.
                int dx = x - xPix;
                int dy = y - yPix;

                if (dx * dx + dy * dy <= size * size)
                {
                    // Assign the currently selected brush color.
                    colorMap[x * totalYPixels + y] = brushColor;
                }
            }
        }
    }
    #endregion

    #region TEXTURE UPDATE
    /*--<summary>-----------------------------------------------------------------*\
    | Transfers the updated color array into the Texture2D.                        |
    | Apply() uploads the changes so Unity can display the updated drawing on the  |
    | board material.                                                              |
    |--<returns>-------------------------------------------------------------------|
    | void                                                                         |
    \*----------------------------------------------------------------------------*/
    void SetTexture()
    {
        generatedTexture.SetPixels(colorMap);
        generatedTexture.Apply();
    }
    #endregion


    #region COLOR SELECTION
    /*--<summary>-----------------------------------------------------------------*\
    | Changes the current brush color.                                             |
    | This method can also be used by other scripts or UI buttons to select a      |
    | custom color.                                                                |
    |--<returns>-------------------------------------------------------------------|
    | void                                                                         |
    \*----------------------------------------------------------------------------*/
    public void SetBrushColor(Color newColor)
    {
        brushColor = newColor;

        Debug.Log("Brush color changed to: " + brushColor);
    }

    /*--<summary>--------------------------------------+--<returns>---------------*\
    | Selects black as the current brush color.        | void                      |
    \*-------------------------------------------------+--------------------------*/
    public void blackButton()
    {
        SetBrushColor(Color.black);
    }

    /*--<summary>--------------------------------------+--<returns>---------------*\
    | Selects red as the current brush color.          | void                      |
    \*-------------------------------------------------+--------------------------*/
    public void redButton()
    {
        SetBrushColor(Color.red);
    }

    /*--<summary>--------------------------------------+--<returns>---------------*\
    | Selects blue as the current brush color.         | void                      |
    \*-------------------------------------------------+--------------------------*/
    public void blueButton()
    {
        SetBrushColor(Color.blue);
    }

    /*--<summary>--------------------------------------+--<returns>---------------*\
    | Selects green as the current brush color.        | void                      |
    \*-------------------------------------------------+--------------------------*/
    public void greenButton()
    {
        SetBrushColor(Color.green);
    }

    /*--<summary>--------------------------------------+--<returns>---------------*\
    | Selects white as the current brush color.        | void                      |
    \*-------------------------------------------------+--------------------------*/
    public void whiteButton()
    {
        SetBrushColor(Color.white);
    }
    #endregion

    #region BOARD RESET
    /*--<summary>-----------------------------------------------------------------*\
    | Fills the entire texture with white pixels.                                  |
    | Can be used to initialize or erase the entire board                          |
    |--<returns>-------------------------------------------------------------------|
    | void                                                                         |
    \*----------------------------------------------------------------------------*/
    public void ResetColor()
    {
        for (int i = 0; i < colorMap.Length; i++)
        {
            colorMap[i] = Color.white;
        }

        SetTexture();

        // Reset interpolation after clearing the board.
        pressedLastFrame = false;
    }
    #endregion
}
