using UnityEngine;
using System.Collections;

[CreateAssetMenu(fileName = "pickupPuffer", menuName = "Pufferfish Pickup")]
public class PickupPuffer : ScriptableObject
{
    // put variables here lolololololol

    private void Awake()
    {
        if(GameManager.call.GameStarted == true)
        {
            Debug.Log("puffer A");
        }
        else
        {
            Debug.Log("puffer B");
        }
    }

    private void OnEnable()
    {
        
    }

    void Blow()
    {
        return;
    }

    private IEnumerator Despawn()
    {
        yield return new WaitForSeconds(6);
        
    }

    private void OnTriggerEnter()
    {
        return;
    }
}
