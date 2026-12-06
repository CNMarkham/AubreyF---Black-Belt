using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class MatchingScriptHard : MonoBehaviour
{
    public List<MemoryButton> buttons = new List<MemoryButton>();
    public Color lighterRed;
    public Color lightRed;
    private List<Color> buttonColours;
    public MemoryButton firstSelection;
    public int points= 3;
    public GameObject itemPrefab;
    public Transform playerHand;
    private void Awake()
    {
        buttonColours = new List<Color>() { Color.red, Color.red, lightRed, lightRed, lighterRed, lighterRed };
    }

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
            // Assign the color to the button's colour. (i relates to the int i = 0 in the beginning of the for loop)
            buttons[i].button.image.color = buttonColours[i];
            buttons[i].GetComponent<MemoryButton>().color = buttonColours[i];
            buttons[i].gameObject.SetActive(true);
        }

        //
    }

    public void Guess(MemoryButton thisButton)
    {
        if (firstSelection == null || firstSelection == thisButton)
        {
            firstSelection = thisButton;
        }
        else if (firstSelection.GetComponent<MemoryButton>().color == thisButton.color)
        {
            firstSelection.gameObject.SetActive(false);
            firstSelection = null;
            thisButton.gameObject.SetActive(false);
            points--;
        }
        else
        {
            firstSelection = null;
        }

        if(points == 0)
        {
            Debug.Log("You Win!");
        }
    }

    public void ResetGame()
    {
        firstSelection = null;
        points = 3;
        Shuffle();




    }
    //when the player clicks the reset button, it will call this function to reset the game.
    public void ResetButtonClicked()
    {
        ResetGame();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetGame();
        }
    }

    //give medicine to player when they win the game
    public void GiveMedicine()
    {
        //instantiate medicine prefab 
        GameObject medicine = Instantiate(itemPrefab, playerHand.position, playerHand.rotation, playerHand);
    }

}
