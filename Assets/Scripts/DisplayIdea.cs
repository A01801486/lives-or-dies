/*================================================================================*\
| Daniel Diaz Romero                                      | November 29th, 2026    |
|                                                                                  |
| DisplayIdea.cs | Public Class where each individual Idea is built. Stored in a   |
| dynamic List                                                                     |
|                                                                                  |
\*================================================================================*/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class DisplayIdea : MonoBehaviour
{
    public List<Idea> _DisplayIdea = new List<Idea>();
    public int displayId;

    public int id;
    public string ideaName;

    //public string ideaDescription;    
    public Sprite spriteImage;

    public TextMeshProUGUI ideaNameText;

    public Idea CurrentIdea { get; private set; } //Acces to idea info


    /*--<summary>-----------------------------------------------------------------*\
    | Allows to get the card && Identifies the used card. Any other script can     |
    | consultate the idea.                                                         |                                                                       |
    \*----------------------------------------------------------------------------*/
    void Start()
    {
        if (displayId < 0 || displayId >= IdeaDataBase.ideaList.Count)
        {
            Debug.LogError("DisplayId fuera del rango de IdeaDataBase.");
            return;
        }

        CurrentIdea = IdeaDataBase.ideaList[displayId];

        id = CurrentIdea.id;
        ideaName = CurrentIdea.ideaName;
        spriteImage = CurrentIdea.spriteImage;

        ideaNameText.text = ideaName;
    }
}