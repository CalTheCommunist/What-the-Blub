using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Linq;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [Tooltip("calls GameManager to use one part of it")]
    public static GameManager call;

    // player references
    public List<PlayerMovement> playerRefList = new(){};

    // pickup references
    [SerializeField] private PickupPuffer pufferItem;
    [SerializeField] private PickupPistol pistolItem;
    public List<PickupPuffer> spawnedPuffers = new() {};
    public List<PickupPistol> spawnedPistols = new() {};

    // game control variables
    public bool GameStarted;

    private void Awake()
    {
        if (call == null)
        {
            // set instance to self if self is only instance
            call = this;
        }
        else if (call != null)
        {
            // if more than one instance then destroy other instances
            call = this;
        }
        GameStarted = false;
    }

    private void DeviceChange(InputDevice inputDevice, InputDeviceChange inputChange)
    {
        CountGamepads();
    }

    private void OnEnable()
    {
        InputSystem.onDeviceChange += DeviceChange;
    }

    private int CountGamepads()
    {
        // this directly queries the system for how many gamepads are connected
        int GamepadCount = InputSystem.devices.OfType<Gamepad>().Count();
        // return gamepad amount as integer
        return GamepadCount;
    }

    private void FixedUpdate()
    {
        if (GameStarted == true)
        {
            if (Time.timeSinceLevelLoad <= 5f)
            {
                CoinFlip();
                if(CoinFlip() == 1)
                {
                    Debug.Log("it is supposed to spawn pufferfish but it is broken rn");
//                    Instantiate(pufferItem);
                }
                else if(CoinFlip() == 0)
                {
                    return;
                }
                else
                {
                    return;
                }
            }

            if (playerRefList.Count == 4)
            {
                return;
            }
            else if(playerRefList.Count == 1)
            {
                SceneManager.LoadScene("VictoryScene");
                GameStarted = false;
            }
        }
    }

    private int CoinFlip()
    {
        var rnd = Random.Range(0, 2);
        int result = Mathf.RoundToInt(rnd);
        return result;
    }

    public void LoadMainGame()
    {
        SceneManager.LoadScene("MainScene");
        GameStarted = true;
    }
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
        GameStarted = false;
    }
    public void QuitTheGame()
    {
        Debug.Log("Don't come back. *door slams shut*");
        Application.Quit();
    }
}
