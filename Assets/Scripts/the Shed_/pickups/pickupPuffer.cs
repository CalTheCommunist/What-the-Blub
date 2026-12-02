using UnityEngine;
using System.Collections;

[CreateAssetMenu(fileName = "PufferPickupClone", menuName = "Pufferfish Pickup")]
public class PickupPuffer : ScriptableObject
{
    // put variables here
    private bool isPickedUp;
    private bool isUsed;

    private void Awake()
    {
        if(GameManager.call.GameStarted == true)
        {
            Debug.Log("puffer A");
            isPickedUp = false;
            isUsed = false;
        }
        else
        {
            Debug.Log("puffer B");
        }
    }

    private IEnumerator Blow()
    {
        yield return new WaitForSeconds(1);
    }

    private IEnumerator Despawn()
    {
        if (isPickedUp == false)
        {
            yield return new WaitForSeconds(6);
            Destroy(this);
        }
        else if (isPickedUp == true && isUsed == true)
        {
            // code to forceibly make the player drop the pickup
        }
    }
}
