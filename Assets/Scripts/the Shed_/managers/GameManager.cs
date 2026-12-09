using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System;

public class GameManager : MonoBehaviour
{
    /// <summary>
    /// Used to call the GameManager to use one of its functions
    /// </summary>
    public static GameManager call;

    // player references
    public List<PlayerMovement> playerRefList = new(){};

    // pickup references

    // game control variables
    public bool GameStarted;
    private Scene CurrentScene;
    private string CurrentSceneName;
    public string DesiredScene;
    public string GameScene = "Map1";
    [SerializeField] private int coinResult;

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
            // don't do anything except the coin and pickup instantiation in here
            if (Time.timeSinceLevelLoad <= 10f)
            {
                StartCoroutine(Coin());
                if (coinResult == 1)
                {
                    Debug.Log("coin hit heads");
                    return;
                    //Instantiate(pufferItem);
                }
                else if (coinResult == 0)
                {
                    Debug.Log("coin hit tails");
                    return;
                    //Instantiate(pistolItem);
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

    private IEnumerator Coin()
    {
        System.Random coin = new();
        coinResult = coin.Next(-1, 2);
        Mathf.RoundToInt(coinResult);
        yield return new WaitForSeconds(45f);
    }

    public void LoadMapSelection()
    {
        SceneManager.LoadScene("MapSelect");
    }
    public void LoadNextScene(string NextScene)
    {
        // try-catch block because i cant trust this fucking shitbox of a game engine
        try
        {
            SceneManager.LoadScene(NextScene);
        }
        catch
        {
            // throw an entire temper tantrum over giving it the wrong thing when this code doesnt work
            throw new NullReferenceException("String passed to function does not point to valid Unity scene file");
        }
    }
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void QuitTheGame()
    {
        Debug.Log("Don't Come Back. *door slams shut*"); //lord X refrence :O
        Application.Quit();
    }
}
