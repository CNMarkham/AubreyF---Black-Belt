using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    //store the icons in a list
    [SerializeField] Sprite[] sprites;
    private List<Sprite> spritePairs;

    //method that prepares pairs by adding each icon twice to create matching pairs
    private void PrepareSprites()
    {
        spritePairs = new List<Sprite>();
        //for statement where i = 0, it must be less than sprites.length, and add 1 to i each time
        for (int i = 0; i < sprites.Length; i++)
        {
            //adding sprites two times to make it a pair
            spritePairs.Add(sprites[i]);
            spritePairs.Add(sprites[i]);
        }
    }
}
