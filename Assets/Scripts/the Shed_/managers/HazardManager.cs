using UnityEngine;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

public class HazardManager : MonoBehaviour
{
    // using the same singleton pattern for the hazardmanager
    public static HazardManager callhaz;

    [SerializeField] private StrongCurrentHazard haz_StrongCurrent;
    [SerializeField] private GeiserHazardard haz_Geyser;
    [SerializeField] private GameObject haz_Japanspecial; //J: "you know what this means, don't lie :3"
    //C:"i've seen enough japanese media to know where this is going O-O"
    [SerializeField] private GameObject haz_TheWorm; //C:"the worm squirm baby!"

    // NOTE: make each hazard add itself, i am not making code to add them all
    public List<GameObject> list_Worms = new() { };
    public List<GeiserHazardard> list_Geysers = new() { };
    private bool wormlistIsEmpty;
    private bool geyserlistIsEmpty;

    // the time limit for a game, 3 minutes in seconds
    private readonly float TimeLimit = 180;

    private void Awake()
    {
        if (callhaz != null)
        {
            callhaz = this;
        }
        else
        {
            callhaz = this;
        }
    }

    private void Start()
    {
        // custom exception for making unity rage on command
        Exception die = new InvalidOperationException();

        if (GameManager.callgame.GameStarted == true)
        {
            if (haz_StrongCurrent != null)
            {
                StartCoroutine(CheckTimeElapsed());
            }
        }
        else
        {
            Debug.LogException(die, this);
        }
    }

    private void FixedUpdate()
    {
        if (wormlistIsEmpty == true)
        {
            Debug.Log("worm list empty");
        }

        if (geyserlistIsEmpty == true)
        {
            Debug.Log("geyser list empty");
        }
    }

    private IEnumerator CheckTimeElapsed()
    {
        yield return new WaitForSeconds(TimeLimit);
        haz_StrongCurrent.CanActivate = !haz_StrongCurrent.CanActivate;
    }

    // Detecting multiple leviathan-class lifeforms in the region. Are you certain whatever you're doing is worth it?
    // this exists purely to keep Start() readable
    public void InitListStates()
    {
        if (!list_Worms.Any() == true)
        {
            Debug.Log("worm list empty");
            wormlistIsEmpty = true;
        }
        else
        {
            wormlistIsEmpty = false;
        }

        if (!list_Geysers.Any() == true)
        {
            Debug.Log("geyser list is empty");
            geyserlistIsEmpty = true;
        }
        else
        {
            geyserlistIsEmpty = false;
        }
    }
}
