/*================================================================================*\
| Daniel Diaz Romero                                      | November 29th, 2026    |
|                                                                                  |
| Idea.cs | public class from which all our ideas will be built off of.            |
|                                                                                  |
\*================================================================================*/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
[System.Serializable]

//Class to store in our dynamic list

/*--<summary>-----------------------------------------------------------------*\
| Class to make & store in our ideas in a dynamic list.                        |
|                                                                              |                                                                       |
\*----------------------------------------------------------------------------*/
public class Idea
{
    public int id;
    public string ideaName;

    //public string ideaDescription;
    public Sprite spriteImage;

    // Variables constructor
    public Idea()
    {
        
    }
    public Idea (int _id, string _ideaName, Sprite _spriteImage/*, string _ideaDescription*/)
    {
        id = _id;
        ideaName =_ideaName;

        //ideaDescription = _ideaDescription;
        spriteImage = _spriteImage;
    }    
}