using UnityEngine;
using System.Collections;

[CreateAssetMenu(fileName = "pickupPuffer", menuName = "Pufferfish Pickup")]
public class PickupPuffer : ScriptableObject
{
    // put variables here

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

    private IEnumerator Blow()
    {
        yield return new WaitForSeconds(1);
    }

    private IEnumerator Despawn()
    {
        yield return new WaitForSeconds(6);
        
    }
}
