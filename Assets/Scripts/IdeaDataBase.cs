/*================================================================================*\
| Daniel Diaz Romero                                      | November 29th, 2026    |
|                                                                                  |
| IdeaDataBase.cs |Public Class where each individual Idea is built. Stored in a   |
| dynamic List                                                                     |
|                                                                                  |
\*================================================================================*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdeaDataBase : MonoBehaviour
{
    public static List<Idea> ideaList = new List<Idea>(); //global information
    //                                                      List of cards to make

    /*--<summary>-----------------------------------------------------------------*\
    | Method where each individual Idea is instantiated.                           |
    |                                                                              |                                                                       |
    \*----------------------------------------------------------------------------*/
    void Awake()
    {
        ideaList.Clear();

        ideaList.Add(new Idea(0, "None", Resources.Load<Sprite>("Images/Nothing") ));
        ideaList.Add(new Idea(1, "Cocodrilo", Resources.Load<Sprite>("Images/Animals/Crocodile") ));
        ideaList.Add(new Idea(2, "Tigre", Resources.Load<Sprite>("Images/Animals/Tiger") ));
        ideaList.Add(new Idea(3, "Perro", Resources.Load<Sprite>("Images/Animals/Dog") ));
        ideaList.Add(new Idea(4, "Oso", Resources.Load<Sprite>("Images/Animals/Bear") ));
        ideaList.Add(new Idea(5, "Águila", Resources.Load<Sprite>("Images/Animals/Eagle") ));
        ideaList.Add(new Idea(6, "Serpiente", Resources.Load<Sprite>("Images/Animals/Snake") ));
        ideaList.Add(new Idea(7, "Hipopótamo", Resources.Load<Sprite>("Images/Animals/Hippo") ));
        ideaList.Add(new Idea(8, "Halcón", Resources.Load<Sprite>("Images/Animals/Hawk") ));
        ideaList.Add(new Idea(9, "Gorila", Resources.Load<Sprite>("Images/Animals/Gorilla") ));
        ideaList.Add(new Idea(10, "Lobo", Resources.Load<Sprite>("Images/Animals/Wolf") ));
        ideaList.Add(new Idea(11, "León", Resources.Load<Sprite>("Images/Animals/Lion") ));
        ideaList.Add(new Idea(12, "Dragón de komodo", Resources.Load<Sprite>("Images/Animals/KomodoDragon") ));
        ideaList.Add(new Idea(13, "Rinocernte", Resources.Load<Sprite>("Images/Animals/Rhyno") ));
        ideaList.Add(new Idea(14, "Elefante", Resources.Load<Sprite>("Images/Animals/Elephant") ));
        ideaList.Add(new Idea(15, "Gallina", Resources.Load<Sprite>("Images/Animals/Hen") ));
    } 
}
