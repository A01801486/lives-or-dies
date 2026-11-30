/*================================================================================*\
| Daniel Díaz Romero........A01801486                        | November 29th, 2026 |
|                                                                                  |
| Drawing.cs | Class for drawing using LineRenderer that allows multiple brush     |
| brush selections.                                                                |
|                                                                                  |
\*================================================================================*/
using UnityEngine;

public class Drawing : MonoBehaviour
{
    //---------Main Objects----------
    public Camera m_camera;
    public GameObject brushBlack;// <--| Brushes
    public GameObject brushRed;
    public GameObject brushBlue;
    public GameObject brushGreen;
    public GameObject brushWhite;

    public int brushCount; //Determines which brush to use

    LineRenderer currentLineRenderer; //"brush itself"

    Vector2 lastPos;

    void Update()
    {
        drawing();
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Adds the point of contact where will be used.                                |
    |--<returns>-------------------------------------------------------------------|
    | void                                                                         |
    \*----------------------------------------------------------------------------*/
    void AddAPoint(Vector2 pointPos)
    {
        currentLineRenderer.positionCount++;
        int positionIndex = currentLineRenderer.positionCount - 1;
        currentLineRenderer.SetPosition(positionIndex, pointPos);
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Knows that poin on the camera, if there isn't will add another point in the  |
    | last position.                                                               |                                                                |
    |--<returns>-------------------------------------------------------------------|
    | void                                                                         |
    \*----------------------------------------------------------------------------*/
    void PointToMousePos()
    {
        Vector2 mousePos = m_camera.ScreenToWorldPoint(Input.mousePosition);
        if(lastPos != mousePos)
        {
            AddAPoint(mousePos);
            lastPos = mousePos;
        }
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Updates brushCount in order to select the color of the brush, calls the      |
    | other AddAPoint & PointToMousePos auxiliary functions.                       |
    |--<returns>-------------------------------------------------------------------|
    | void                                                                         |
    \*----------------------------------------------------------------------------*/
    void drawing()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            if (brushCount == 0)
            {
                CreateBrushBlack();
            }

            if (brushCount == 1)
            {
                CreateBrushRed();
            }

            if (brushCount == 2)
            {
                CreateBrushBlue();
            }

            if (brushCount == 3)
            {
                CreateBrushGreen();
            }

            if (brushCount == 4)
            {
                CreateBrushWhite();
            }
        }
        else if (Input.GetKey(KeyCode.Mouse0))
        {
            PointToMousePos();
        }
        else
        {
            currentLineRenderer = null;   
        }
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Functions that updates the brushCount, for each Button                       |
    |--<returns>-------------------------------------------------------------------|
    | void                                                                         |
    \*----------------------------------------------------------------------------*/


    public void blackButton()
    {
        brushCount = 0;
    }

    public void redButton()
    {
        brushCount = 1;
    }

    public void blueButton()
    {
        brushCount = 2;
    }

    public void greenButton()
    {
        brushCount = 3;
    }

    public void whiteButton()
    {
        brushCount = 4;
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Functions that creates the brush object for each color.                      |
    |--<returns>-------------------------------------------------------------------|
    | void                                                                         |
    \*----------------------------------------------------------------------------*/
    void CreateBrushBlack()
    {
        GameObject brushInstance = Instantiate(brushBlack);
        currentLineRenderer = brushInstance.GetComponent<LineRenderer>();
        // cuz u gotta have 2 points to start a line renderer.

        Vector2 mousePos = m_camera.ScreenToWorldPoint(Input.mousePosition);
        currentLineRenderer.SetPosition(0, mousePos);
        currentLineRenderer.SetPosition(1, mousePos);
    }

    void CreateBrushRed()
    {
        GameObject brushInstance = Instantiate(brushRed);
        currentLineRenderer = brushInstance.GetComponent<LineRenderer>();
        // cuz u gotta have 2 points to start a line renderer.

        Vector2 mousePos = m_camera.ScreenToWorldPoint(Input.mousePosition);
        currentLineRenderer.SetPosition(0, mousePos);
        currentLineRenderer.SetPosition(1, mousePos);
    }

    void CreateBrushBlue()
    {
        GameObject brushInstance = Instantiate(brushBlue);
        currentLineRenderer = brushInstance.GetComponent<LineRenderer>();
        // cuz u gotta have 2 points to start a line renderer.

        Vector2 mousePos = m_camera.ScreenToWorldPoint(Input.mousePosition);
        currentLineRenderer.SetPosition(0, mousePos);
        currentLineRenderer.SetPosition(1, mousePos);
    }

    void CreateBrushGreen()
    {
        GameObject brushInstance = Instantiate(brushGreen);
        currentLineRenderer = brushInstance.GetComponent<LineRenderer>();
        // cuz u gotta have 2 points to start a line renderer.

        Vector2 mousePos = m_camera.ScreenToWorldPoint(Input.mousePosition);
        currentLineRenderer.SetPosition(0, mousePos);
        currentLineRenderer.SetPosition(1, mousePos);
    }

    void CreateBrushWhite()
    {
        GameObject brushInstance = Instantiate(brushWhite);
        currentLineRenderer = brushInstance.GetComponent<LineRenderer>();
        // cuz u gotta have 2 points to start a line renderer.

        Vector2 mousePos = m_camera.ScreenToWorldPoint(Input.mousePosition);
        currentLineRenderer.SetPosition(0, mousePos);
        currentLineRenderer.SetPosition(1, mousePos);
    }
    

}
