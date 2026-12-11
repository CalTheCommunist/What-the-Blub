using UnityEngine;
using System.Collections.Generic;

public class HazardManager : MonoBehaviour
{
    [SerializeField] private StrongCurrentHazard haz_StrongCurrent;
    [SerializeField] private GameObject haz_Geyser;
    [SerializeField] private GameObject haz_Japanspecial; //J: "you know what this means, don't lie :3"
    //C:"i've seen enough japanese media to know where this is going O-O"
    [SerializeField] private GameObject haz_TheWorm; //C:"the worm squirm baby!"

    //NOTE: manually fill each list, otherwise NullReferenceException
    public List<GameObject> list_Worms = new() { };
    public List<GameObject> list_Geysers = new() { };

    private void Start()
    {
        InvokeRepeating(nameof(SetStrongFlow), 8, 8);
    }

    private void SetStrongFlow()
    {
        // dumb hackfix but it works like half the time
        haz_StrongCurrent.CanActivate = !haz_StrongCurrent.CanActivate;

    }
}
