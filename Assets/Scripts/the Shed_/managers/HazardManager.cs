using UnityEngine;
using System;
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

        if(GameManager.callgame.GameStarted == true)
        {
            StartCoroutine(CheckTimeElapsed());
        }
        else
        {
            Debug.LogException(die, this);
        }
    }

    private IEnumerator CheckTimeElapsed()
    {
        yield return new WaitForSeconds(TimeLimit);
        haz_StrongCurrent.CanActivate = !haz_StrongCurrent.CanActivate;
    }
}
