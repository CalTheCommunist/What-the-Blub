using UnityEngine;
using System.Collections.Generic;

public class HazardManager : MonoBehaviour
{
    [SerializeField] private GameObject haz_StrongFlow;
    [SerializeField] private GameObject haz_Blowhole; //C:"ITS A GEISER! GEISER. G-E-I-S-E-R! you dirty minded folk."
    //J: "a blowhole is also the anatomical feature of cetaceans, allowing them to breathe air, making it comparable to nostrils on mammals"
    [SerializeField] private GameObject haz_Japanspecial; //J: "you know what this means, don't lie :3"
    //C:"i've seen enough japanese media to know where this is going O-O"
    [SerializeField] private GameObject haz_TheWorm; //C:"the worm squirm baby!"

    //NOTE: manually fill each list, otherwise NullReferenceException
    public List<GameObject> list_Worms = new() { };
    public List<GameObject> list_Geysers = new() { };

    private void Start()
    {
        if(GameManager.call.GameStarted == true)
        {
            // this somehow manages to fuck up the actual pushing part of the strong current hazard
            InvokeRepeating(nameof(SetStrongFlow), 10, 10);
        }
    }

    private void SetStrongFlow()
    {
        haz_StrongFlow.SetActive(!haz_StrongFlow.activeSelf);
        Debug.Log(haz_StrongFlow.activeSelf);
    }
}
