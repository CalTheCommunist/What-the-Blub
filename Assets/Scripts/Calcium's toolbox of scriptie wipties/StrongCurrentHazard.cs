using UnityEngine;
using System.Collections.Generic;


public class StrongCurrentHazard : MonoBehaviour
{
    private List<GameObject> players = new(){ };
    private GameObject PlayerObject;
    private Rigidbody playerRB;
    
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerObject = other.gameObject;
            if (!players.Contains(PlayerObject))
            {
                players.Add(PlayerObject);
            }
        }
        foreach (var p in players)
        {

            Push(p);
        }
    }
    private void Push(GameObject Person)
    {
        playerRB = Person.GetComponent<Rigidbody>();
        playerRB.AddForce(0, 0, 0.5f);
    }
    private void OnTriggerExit(Collider other)
    {
        PlayerObject = other.gameObject;
        if (players.Contains(PlayerObject))
        {
            players.Remove(PlayerObject);
        }
    }
}
