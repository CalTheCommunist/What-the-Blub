using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class HazardManager : MonoBehaviour
{
    [SerializeField] private GameObject haz_StrongFlow;
    [SerializeField] private GameObject haz_Blowhole;
    [SerializeField] private GameObject haz_Japanspecial; // you know what this means, don't lie :3
    [SerializeField] private GameObject haz_TheWorm;

    //NOTE: manually fill each list, otherwise NullReferenceException
    public List<GameObject> list_Worms = new() { };
    public List<GameObject> list_Geysers = new() { };

    private void FixedUpdate()
    {
        if(GameManager.call.GameStarted == true)
        {
            StartCoroutine(SetStrongFlow());
        }
    }

    private IEnumerator SetStrongFlow()
    {
        yield return new WaitForSecondsRealtime(8f);
        haz_StrongFlow.SetActive(true);
        yield return new WaitForSecondsRealtime(4f);
        haz_StrongFlow.SetActive(false);
        yield return new WaitForSecondsRealtime(4f);
    }
}
