using UnityEngine;
using UnityEngine.UI;

public class ramMechanic : MonoBehaviour
{
    [SerializeField] private BoxCollider _ramcollider;
    private PlayerMovement _playerMovement;
    private PlayerMovement _OtherPLayerMovement;
    Vector3 pushDir;
    [SerializeField]private bool canRam;
    [SerializeField] private Image CDIndicatorFill;
    [SerializeField] private Image CDIndicator;


    private float CDbase = 4f;
    private float Cooldown;
    [SerializeField]private GameObject RamEffect;
    private ParticleSystem Ramparticles;

    void Start()
    {
        CDIndicator.enabled = false;
        Cooldown = CDbase;
        canRam = false;
        _playerMovement = GetComponent<PlayerMovement>();
        
        _ramcollider.enabled = false;
       
        Ramparticles = RamEffect.GetComponent<ParticleSystem>();
    }

   
    void Update()
    {
        if(_playerMovement.isRamming == true)
        {
            _ramcollider.enabled = true;
            
        }
        else
        {
            _ramcollider.enabled = false;
        }
        //cooldown functionality
        if (canRam == false)
        {
            _playerMovement.isRamming = false;
            Cooldown = Cooldown - Time.deltaTime;
            CDIndicator.enabled = true;
            UpdateCDIndicator();
            if(Cooldown <= 0)
            {
             Ramparticles.Stop();
                CDIndicator.enabled = false;
                canRam =true;
                Cooldown = CDbase;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (canRam == true && _playerMovement.BeingKnockedBack == false)
        {
            if (other.gameObject.CompareTag("Player") && other != this)
            {
                if (other.TryGetComponent<PlayerMovement>(out PlayerMovement otherMovement))
                {
                    Ramparticles.Play(withChildren:true);
                    _OtherPLayerMovement = other.GetComponent<PlayerMovement>();
                    pushDir = this.transform.forward;
                    _OtherPLayerMovement.KnockBack(10, pushDir);
                    otherMovement.BeingKnockedBack = true;
                    canRam = false;
                    
                }
                else
                {
                    return;
                }
            }
        }
    }
    void UpdateCDIndicator()
    {
        CDIndicatorFill.fillAmount = Cooldown / CDbase;
    }

}
