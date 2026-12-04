using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Linq;
using System.Collections.Generic;
using System.Collections;
using System.Threading.Tasks;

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

    private async void FixedUpdate()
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
            if (Time.timeSinceLevelLoad <= 5f)
            {
                Task<int> coin = Task.Run(() => {
                    int side = Random.Range(0, 1);
                    Mathf.RoundToInt(side);
                    return side; });
                await coin;
                if (coin.Result == 1)
                {
                    Debug.Log("coin hit heads");
                    //Instantiate(pufferItem);
                }
                else if (coin.Result == 0)
                {
                    Debug.Log("coin hit tails");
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

/*    private async Task<int> CoinFlip()
    {
        var rnd = Random.Range(0, 1);
        int result = Mathf.RoundToInt(rnd);
        await Task.Delay(1000);
        return result;
    }*/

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
