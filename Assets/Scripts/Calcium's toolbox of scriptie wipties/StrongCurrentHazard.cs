using UnityEngine;
using System.Collections.Generic;


public class StrongCurrentHazard : MonoBehaviour
{
    [SerializeField] private List<GameObject> players = new(){};
    private GameObject PlayerObject;
    private Rigidbody playerRB;
    [SerializeField] private float PushForce = 100f;
    public bool CanActivate = true;

    private void OnTriggerStay(Collider other)
    {
        if (CanActivate == true)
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
    }
    private void Push(GameObject Person)
    {
        playerRB = Person.GetComponent<Rigidbody>();
        playerRB.AddForce(-PushForce, 0, 0, ForceMode.Force);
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
