using UnityEngine;

public abstract class Hazard : MonoBehaviour
{
    /// <summary>
    /// Define the function of a hazard. Must be protected as well or else compile error
    /// </summary>
    protected abstract void HazardFunc(BoxCollider triggerBox);
}
