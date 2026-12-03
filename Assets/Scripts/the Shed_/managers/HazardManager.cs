using UnityEngine;
using System.Collections.Generic;

public class HazardManager : MonoBehaviour
{
    [SerializeField] private GameObject haz_StrongFlow;
    [SerializeField] private GameObject haz_Blowhole;
    [SerializeField] private GameObject haz_Japanspecial; // you know what this means, don't lie :3
    [SerializeField] private GameObject haz_TheWorm;

    public List<GameObject> list_Worms = new() { };

    private void Awake()
    {
        return;
    }

    private void SetStrongFlow()
    {

    }
}
