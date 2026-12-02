using UnityEngine;

public abstract class Hazard : MonoBehaviour
{
    //private BoxCollider triggerbox;
    // gonna figure inheritance out more later

    /// <summary>
    /// Define the function of a hazard. Must be protected as well or else compile error
    /// </summary>
    protected abstract void HazardFunc();
}
