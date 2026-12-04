using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Linq;
using System.Collections.Generic;
using System.Collections;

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
    private Scene CurrentScene;
    private string CurrentSceneName;
    public string DesiredScene;
    public string GameScene = "MainScene";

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
        StartCoroutine(GetCurrentScene());
        if(CurrentSceneName == DesiredScene)
        {
            GameStarted = true;
        }
        else
        {
            GameStarted = false;
        }

        if (GameStarted == true)
        {
            if (Time.timeSinceLevelLoad <= 5f || CurrentSceneName == DesiredScene)
            {
                CoinFlip();
                if (CoinFlip() == 1)
                {
                    return;
                    //                    Instantiate(pufferItem);
                }
                else if (CoinFlip() == 0)
                {
                    return;
                    //                    Instantiate(pistolItem);
                }
                else if (CoinFlip() != 0 && CoinFlip() != 1)
                {
                    Debug.LogWarning("coin flip hit result that is neither 1 or 0");
                }
            }

            if (playerRefList.Count == 4)
            {
                return;
            }
            else if (playerRefList.Count == 1)
            {
                SceneManager.LoadScene("VictoryScene");
                GameStarted = false;
            }
        }
    }

    private IEnumerator GetCurrentScene()
    {
        CurrentScene = SceneManager.GetActiveScene();
        CurrentSceneName = CurrentScene.name;
        yield return new WaitForSeconds(30f);
    }

    private int CoinFlip()
    {
        var rnd = Random.Range(-1, 2);
        int result = Mathf.RoundToInt(rnd);
        return result;
    }

    public void LoadMainGame()
    {
        SceneManager.LoadScene("MainScene");
    }
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void QuitTheGame()
    {
        Debug.Log("Don't come back. *door slams shut*");
        Application.Quit();
    }
}
