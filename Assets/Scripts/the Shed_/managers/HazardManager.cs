using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class HazardManager : MonoBehaviour
{
    [SerializeField] private GameObject haz_StrongFlow;
    [SerializeField] private GameObject haz_Blowhole;
    [SerializeField] private GameObject haz_Japanspecial; // you know what this means, don't lie :3
    [SerializeField] private GameObject haz_TheWorm;

    public List<GameObject> list_Worms = new() { };
    public List<GameObject> list_Geysers = new() { };

    private void Awake()
    {
        return;
    }

    private void FixedUpdate()
    {
        if(GameManager.call.GameStarted == true)
        {
            InvokeRepeating(nameof(SetStrongFlow), 5, 1);
            Debug.Log(haz_StrongFlow.activeSelf);
        }
    }

    private IEnumerator SetStrongFlow()
    {
        Debug.Log("it should be enabled");
        haz_StrongFlow.SetActive(true);
        yield return new WaitForSecondsRealtime(3);
        haz_StrongFlow.SetActive(false);
    }
}
