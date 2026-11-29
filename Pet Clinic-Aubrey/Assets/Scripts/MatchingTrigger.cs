using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MatchingTrigger : MonoBehaviour
{
    public GameObject matchingMinigame;
    public GameObject matchingMinigameHard;
    public bool petReady;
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
        if (collision.gameObject.CompareTag("Player") && petReady)
        {
            matchingMinigame.SetActive(true);
            matchingMinigameHard.SetActive(true);
            Debug.Log(gameObject.name);
        }
    }
}
