using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MatchingScript : MonoBehaviour
{
    public List<MemoryButton> buttons = new List<MemoryButton>();
    private List<Color> buttonColours = new List<Color>() { Color.red, Color.red, Color.blue, Color.blue, Color.yellow, Color.yellow };

    private void Start()
    {
        Shuffle();
    }

    public void Shuffle()
    {
        // Shuffle the buttonColours list
        for (int i = 0; i < buttonColours.Count; i++)
        {
            // Swap the current color with a random color from the remaining colors
            Color temp = buttonColours[i];
            int randomIndex = Random.Range(i, buttonColours.Count);
            // Swap the colors
            buttonColours[i] = buttonColours[randomIndex];
            buttonColours[randomIndex] = temp;
        }
        // Assign the shuffled colors to the buttons
        for (int i = 0; i < buttons.Count; i++)
        {
            // Assign the color to the button's colour.
            buttons[i].button.image.color = buttonColours[i];
            buttons[i].gameObject.SetActive(true);
        }
    }
}
