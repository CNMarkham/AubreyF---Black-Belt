using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DialogueEditor;
using Unity.VisualScripting;

public class DivaCharacter : MonoBehaviour
{
    public GameObject pet;
    public bool spokenTo = false;
    public void GivePet(GameObject Timothy)
    {
        //Makes Timothy a Father(parent)
        pet.transform.parent = Timothy.transform;
        //Takes position of pet to go to timothy.
        pet.transform.position = Timothy.transform.position; 
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player") && !spokenTo)
        {
            ConversationManager.Instance.StartConversation(this.GetComponent<NPCConversation>());
            Cursor.lockState = CursorLockMode.Confined;
            spokenTo=true;
            GetComponent<Owner>().hasPet = false;
        }
    }


}
