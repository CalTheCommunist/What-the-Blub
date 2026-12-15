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

    // game control variables
    public bool GameStarted;
    private Scene CurrentScene;
    private string CurrentSceneName;
    public string DesiredScene;
    public string GameScene = "Map1";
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
            if (Time.timeSinceLevelLoad <= 10f)
            {
                StartCoroutine(Coin());
                return;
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

    // expected behavior: runs only every 10 seconds
    // actual behavior: runs every frame and compiler complains about value assignments
    private IEnumerator Coin()
    {
        bool canFlip = false;
        System.Random coin = new();
        coinResult = coin.Next(0, 1);
        Mathf.RoundToInt(coinResult);

        yield return new WaitForSeconds(10f);
        canFlip = true;
        if(canFlip == true)
        {
            if(coinResult == 0)
            {
                Debug.Log("coin hit tails");
            }
            else if(coinResult == 1)
            {
                Debug.Log("coin hit heads");
            }
            yield return new WaitForSeconds(3f);
        }
        else
        {
            yield return new WaitForSeconds(3f);
        }
    }

    public void LoadMapSelection()
    {
        SceneManager.LoadScene("MapSelect");
    }
    public void LoadNextScene(string NextScene)
    {
        // try-catch block because i cant trust this shitbox of a game engine and the people i work with
        try
        {
            SceneManager.LoadScene(NextScene);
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
