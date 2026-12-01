using Fusion;
using UnityEngine;
using static Unity.Collections.Unicode;
using Photon.Realtime;
using TMPro;
using WebSocketSharp;

public class FusionConnector : MonoBehaviour
{
    public string LocalPlayerName { get; set; }

    public string LocalRoomName { get; set; }

    [SerializeField, Tooltip("The network runner prefab that will be instantiated when looking starting the game.")]
    private NetworkRunner _networkRunnerPrefab;

    [Tooltip("The canvas group that handles interactivity for the game.")]
    public CanvasGroup canvasGroup;

    [Tooltip("The GameObject that contains the main menu.")]
    public GameObject mainMenuObject;

    [Tooltip("The Game Object that handles the game itself")]
    public GameObject mainGameObject;

    [Tooltip("GameObject that appears if there is a network error when trying to join a room.")]
    public GameObject errorMessageObject;

    [Tooltip("The GameObject that displays the button to start the game.")]
    public GameObject showGameButton;

    [Tooltip("Text object that displays the room name.")]
    public TextMeshProUGUI roomName;

    [Tooltip("Prefab for the trivia game itself.")]
    public NetworkObject triviaGamePrefab;

    public Transform playerContainer;

    [Tooltip("The message shown before starting the game.")]
    public TextMeshProUGUI preGameMessageMaster;
    
    [Tooltip("The message shown before starting the game.")]
    public TextMeshProUGUI preGameMessageClient;

    public bool isButtonCreate = false;

    public static FusionConnector Instance { get; private set; }

    private void Awake()
    {
        Application.targetFrameRate = 60;

        if (Instance != null)
        {
            Destroy(gameObject);
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        Instance = null;
    }

    public async void StartGame(bool isCreate)
    {
        canvasGroup.interactable = false;

        isButtonCreate = isCreate;

        //StartGameArgs startGameArgs = new StartGameArgs()
        //{
        //    GameMode = GameMode.Shared,
        //    SessionName = joinRandomRoom ? string.Empty : roomName.text,
        //    PlayerCount = 20,
        //};

        if (!LocalRoomName.IsNullOrEmpty())
        {
            LocalRoomName = LocalRoomName.ToUpper();

            StartGameArgs startGameArgs = new StartGameArgs()
            {
                GameMode = GameMode.Shared,
                SessionName = LocalRoomName,
                PlayerCount = 20,
            };

            NetworkRunner newRunner = Instantiate(_networkRunnerPrefab);

            StartGameResult result = await newRunner.StartGame(startGameArgs);

            if (result.Ok)
            {
                //roomName.text = roomName.text + " " + newRunner.SessionInfo.Name;
                GoToGame();
            }
            else
            {
                roomName.text = string.Empty;

                GoToMainMenu();

                errorMessageObject.SetActive(true);
                TextMeshProUGUI gui = errorMessageObject.GetComponentInChildren<TextMeshProUGUI>();
                if (gui)
                    gui.text = gui.text;

                Debug.LogError(result.ErrorMessage);
            }
        }
        canvasGroup.interactable = true;
    }

    public void GoToMainMenu()
    {
        mainMenuObject.SetActive(true);
        mainGameObject.SetActive(false);
    }

    public void GoToGame()
    {
        mainMenuObject.SetActive(false);
        mainGameObject.SetActive(true);
        
    }

    internal void OnPlayerJoin(NetworkRunner runner)
    {
        // Only set pregame messages if the game hasn't started.
        if (TriviaManager.TriviaManagerPresent)
        {
            return;
        }

        if (runner.IsSharedModeMasterClient && !isButtonCreate)
        {
            TriviaPlayer.LocalPlayer.Despawned(runner, false);
            runner.Shutdown(true);

            roomName.text = string.Empty;

            GoToMainMenu();

            errorMessageObject.SetActive(true);
            TextMeshProUGUI gui = errorMessageObject.GetComponentInChildren<TextMeshProUGUI>();
            if (gui)
                gui.text = gui.text;
        }
        else if (isButtonCreate && runner.SessionInfo.Name.Equals(NetworkRunner.Instances[0].SessionInfo.Name) && NetworkRunner.Instances.Count > 1)
        {
            TriviaPlayer.LocalPlayer.Despawned(runner, false);
            runner.Shutdown(true);

            roomName.text = string.Empty;

            GoToMainMenu();

            errorMessageObject.SetActive(true);
            TextMeshProUGUI gui = errorMessageObject.GetComponentInChildren<TextMeshProUGUI>();
            if (gui)
                gui.text = gui.text;
        }
        else if (runner.IsSharedModeMasterClient && isButtonCreate)
        {
            preGameMessageMaster.gameObject.SetActive(true);
            preGameMessageClient.gameObject.SetActive(false);
        }
        else
        {
            preGameMessageMaster.gameObject.SetActive(false);
            preGameMessageClient.gameObject.SetActive(true);
        }
    }
    //public void SetPregameMessage(string message)
    //{
    //    preGameMessageMaster.text = message;
    //    preGameMessageClient.text = message;
    //}

    public void StartTriviaGame()
    {
        NetworkRunner runner = null;
        // If no runner has been assigned, we cannot start the game
        if (NetworkRunner.Instances.Count > 0)
        {
            runner = NetworkRunner.Instances[0];
        }

        if (runner == null)
        {
            Debug.Log("No runner found.");
            return;
        }

        // If no trivia manager has been made and we are the master mode client.
        // Redundant but being safe.
        if (TriviaPlayer.LocalPlayer.IsMasterClient == true && !TriviaManager.TriviaManagerPresent)
        {
            runner.Spawn(triviaGamePrefab);
            showGameButton.SetActive(false);
        }
    }
}
