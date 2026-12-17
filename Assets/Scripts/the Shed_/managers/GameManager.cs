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
    /// Invoke the GameManager without actually having a reference to it
    /// </summary>
    public static GameManager callgame;

    // player references
    public List<PlayerMovement> playerRefList = new(){};

    // pickup references
    private bool PickupSpawnedRecently;

    // game control variables
    public bool GameStarted;
    private Scene CurrentScene;
    private string CurrentSceneName;
    // manually add each new game map to this array, otherwise GameManager will start bitching and moaning
    private readonly string[] GameSceneArr = {"Map1", "Map2", };
    [SerializeField] private int coinResult;

    private void Awake()
    {
        if (callgame == null)
        {
            // set instance to self if self is only instance
            callgame = this;
        }
        else if (callgame != null)
        {
            // if more than one instance then destroy other instances
            callgame = this;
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
        foreach (string l in GameSceneArr)
        {
            if (l == CurrentSceneName || CurrentSceneName == "DevScene")
            {
                GameStarted = true;
                break;
            }
            else
            {
                GameStarted = false;
                break;
            }
        }

        if (GameStarted == true)
        {
            if (Time.timeSinceLevelLoad <= 10f)
            {
                StartCoroutine(Coin());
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
        coinResult = coin.Next(0, 1);
        Mathf.RoundToInt(coinResult);

        float PickupRateLimiter = 10f;
        PickupRateLimiter -= Time.deltaTime;
        if (PickupRateLimiter <= 0.0f)
        {
            PickupSpawnedRecently = false;
        }

        if(PickupSpawnedRecently == false)
        {
            if(coinResult == 0)
            {
                Debug.Log("coin hit tails");
                PickupSpawnedRecently = true;
            }
            else if(coinResult == 1)
            {
                Debug.Log("coin hit heads");
                PickupSpawnedRecently = true;
            }
            yield return new WaitForSeconds(5f);
        }
        else
        {
            yield return new WaitForSeconds(5f);
        }
    }

    public void LoadMapSelection()
    {
        SceneManager.LoadScene("MapSelect");
    }
    public void LoadNextScene(string NextScene)
    {
        // try-catch block because i cant trust this shitbox of a game engine and people in general
        try
        {
            SceneManager.LoadScene(NextScene);
            HazardManager.callhaz.InitListStates();
        }
        catch
        {
            // throw an entire temper tantrum over giving it the wrong thing when this code doesnt work
            throw new NullReferenceException("String passed to function does not point to Unity scene file");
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
