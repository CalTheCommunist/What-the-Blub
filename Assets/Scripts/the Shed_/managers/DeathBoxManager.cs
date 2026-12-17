using UnityEngine;

public class DeathBoxManager : MonoBehaviour
{
    private BoxCollider m_killerbox;

    private void Awake()
    {
        m_killerbox = GetComponent<BoxCollider>();
    }

    // the only thing this manages is disabling players if they fall off
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            GameManager.callgame.playerRefList.Remove(other.gameObject.GetComponent<PlayerMovement>());
            other.gameObject.SetActive(false);
        }
    }
}
