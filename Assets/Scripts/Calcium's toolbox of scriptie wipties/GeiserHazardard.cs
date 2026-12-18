using System.Collections.Generic;
using UnityEngine;

public class GeiserHazardard : MonoBehaviour
{
    [SerializeField] private List<GameObject> players = new() { };
    private GameObject PlayerObject;
    private Rigidbody playerRB;

    private void Start()
    {
        HazardManager.callhaz.list_Geysers.Add(this);
    }

    private void FixedUpdate()
    {
        foreach (var p in players)
        {

            Push(p);
        }
        
    }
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
    }
    private void Push(GameObject Person)
    {
        playerRB = Person.GetComponent<Rigidbody>();
        playerRB.AddForce(0, 1000, 0);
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
