using DialogueEditor;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Table : MonoBehaviour
{
    public GameObject pet;
    public bool hasPet = false;
    public MatchingTrigger matchingTrigger;
    public MatchingMinigameHard matchingMinigameHard;
    public void PutPet(GameObject table)
    {
        //Makes table a parent
        pet.transform.parent = table.transform;
        //Takes position of pet to go to table.
        pet.transform.position = table.transform.position;
        hasPet = true;

        matchingTrigger.petReady = true;
        matchingMinigameHard.petReady = true;
    }
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player") && !hasPet)
        {
            ConversationManager.Instance.StartConversation(this.GetComponent<NPCConversation>());
            Cursor.lockState = CursorLockMode.Confined;
        }
    }
}
