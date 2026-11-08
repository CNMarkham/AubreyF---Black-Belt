using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DialogueEditor;

public class DivaCharacter : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            ConversationManager.Instance.StartConversation(this.GetComponent<NPCConversation>());
            Cursor.lockState = CursorLockMode.Confined;
        }
    }
}
