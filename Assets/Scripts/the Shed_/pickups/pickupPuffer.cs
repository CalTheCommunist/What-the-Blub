using UnityEngine;
using System.Collections;

[CreateAssetMenu(fileName = "PufferPickupClone", menuName = "Pufferfish Pickup")]
public class PickupPuffer : ScriptableObject
{
    private enum UseStates {Unused, Held, Used, Nil}
    private UseStates UseState = UseStates.Nil;

    private void Awake()
    {
        if(GameManager.call.GameStarted == true)
        {
            Debug.Log("puffer A");
            UseState = UseStates.Unused;
        }
        else
        {
            Debug.Log("puffer B");
        }
    }

    private void OnEnable()
    {
        GameManager.call.spawnedPuffers.Add(this);
        switch (UseState)
        {
            case UseStates.Unused:
                Despawn();
                break;
            case UseStates.Held:
                break;
            case UseStates.Used:
                UnhandMe();
                break;
            default:
                break;
        }
    }

    private IEnumerator Blow()
    {
        yield return new WaitForSeconds(1);
        UseState = UseStates.Used;
    }

    private void UnhandMe()
    {
        // code for forcibly making the player remove the pickup
        Debug.Log("unhand me you lobotomite");
    }

    private IEnumerator Despawn()
    {
        if (UseState != UseStates.Used && UseState != UseStates.Held)
        {
            yield return new WaitForSeconds(6);
            GameManager.call.spawnedPuffers.Remove(this);
            Destroy(this);
        }
        else
        {
            yield return null;
        }
    }
}
