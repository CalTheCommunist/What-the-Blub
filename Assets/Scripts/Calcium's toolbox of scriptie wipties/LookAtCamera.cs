using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    [SerializeField] private GameObject Maincamera;
    void Start()
    {
        
    }

    
    void Update()
    {
        transform.LookAt(Maincamera.transform);
    }
}
