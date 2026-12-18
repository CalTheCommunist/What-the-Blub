using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    [SerializeField] private Camera Maincamera;
    void Start()
    {
        
    }

    void Update()
    {
        transform.LookAt(Maincamera.transform);
    }
}
