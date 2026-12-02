using UnityEngine;
using System.Collections.Generic;


public class StrongCurrentHazard : MonoBehaviour
{
    private List<GameObject> players = new(){ };
    private GameObject PlayerObject;
    private Rigidbody playerRB;
    
    void Start()
    {
        
    }

    
    void Update()
    {
      
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("player"))
        {
            PlayerObject = other.GetComponent<GameObject>();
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
}
