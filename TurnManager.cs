using UnityEngine;
using Photon.Pun;
using ExitGames.Client.Photon;
using TMPro;
using Photon.Realtime;

public class TurnManager : MonoBehaviourPunCallbacks
{
    [SerializeField] TMP_Text textTime;
    [SerializeField] TMP_Text textCurrentPlayer;

    public static TurnManager Instance;

    [Header("設定")]
    public float initialTotalTime = 600f; 
    public int CurrentTurnPlayerID { get; private set; } = 0;

    private float[] playerRemainingTimes = new float[2]; 
    private int lastTurnStartTime;
    private bool isTimerRunning = false;

    void Awake() => Instance = this;

    void Start()
    {
        playerRemainingTimes[0] = initialTotalTime;
        playerRemainingTimes[1] = initialTotalTime;

        if (!PhotonNetwork.InRoom) return;

        Hashtable currentProps = PhotonNetwork.CurrentRoom.CustomProperties;

        if (currentProps.ContainsKey("CurrentTurn"))
            CurrentTurnPlayerID = (int)currentProps["CurrentTurn"];

        if (currentProps.ContainsKey("Time0"))
            playerRemainingTimes[0] = (float)currentProps["Time0"];

        if (currentProps.ContainsKey("Time1"))
            playerRemainingTimes[1] = (float)currentProps["Time1"];

        if (currentProps.ContainsKey("TurnStartTime"))
        {
            lastTurnStartTime = (int)currentProps["TurnStartTime"];
            isTimerRunning = true; 
        }

        if (PhotonNetwork.IsMasterClient && !currentProps.ContainsKey("TurnStartTime"))
        {
            int currentTimestamp = PhotonNetwork.ServerTimestamp; 

            Hashtable props = new Hashtable
        {
            { "CurrentTurn", 0 },
            { "Time0", initialTotalTime },
            { "Time1", initialTotalTime },
            { "TurnStartTime", currentTimestamp }
        };
            PhotonNetwork.CurrentRoom.SetCustomProperties(props);

            lastTurnStartTime = currentTimestamp;
            isTimerRunning = true;
        }
    }

    public bool IsMyTurn()
    {
        return GameSceneManager.Instance.myID == CurrentTurnPlayerID;
    }

    public void SwitchTurn()
    {
        int currentTimestamp = PhotonNetwork.ServerTimestamp;

        int msElapsed = unchecked(currentTimestamp - lastTurnStartTime);
        float elapsedSinceLastSwitch = msElapsed / 1000f;

        float newTime = playerRemainingTimes[CurrentTurnPlayerID] - elapsedSinceLastSwitch;


        if (newTime < 30f)
        {
            newTime += 30f;
        }

        int nextTurn = (CurrentTurnPlayerID == 0) ? 1 : 0;

        Hashtable props = new Hashtable();
        props.Add("CurrentTurn", nextTurn);
        props.Add("TurnStartTime", currentTimestamp);
        props.Add("Time" + CurrentTurnPlayerID, newTime); 

        PhotonNetwork.CurrentRoom.SetCustomProperties(props);
    }

    public override void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
    {
        if (propertiesThatChanged.ContainsKey("CurrentTurn"))
            CurrentTurnPlayerID = (int)propertiesThatChanged["CurrentTurn"];

        if (propertiesThatChanged.ContainsKey("Time0"))
            playerRemainingTimes[0] = (float)propertiesThatChanged["Time0"];

        if (propertiesThatChanged.ContainsKey("Time1"))
            playerRemainingTimes[1] = (float)propertiesThatChanged["Time1"];

        if (propertiesThatChanged.ContainsKey("TurnStartTime"))
        {
            lastTurnStartTime = (int)propertiesThatChanged["TurnStartTime"];
            isTimerRunning = true;
        }
    }

    void Update()
    {
        if (!isTimerRunning) return;

        int currentTimestamp = PhotonNetwork.ServerTimestamp;

        int msElapsed = unchecked(currentTimestamp - lastTurnStartTime);
        float elapsedTime = msElapsed / 1000f;

        float displayTime = playerRemainingTimes[CurrentTurnPlayerID] - elapsedTime;

        if (displayTime <= 0)
        {
            displayTime = 0;
            if (CurrentTurnPlayerID == 0)
            {
                GameResult.winner = ChessColor.White;
            }
            else
            {
                GameResult.winner = ChessColor.Black;
            }
            EndGame();
        }

        // 更新 UI
        textTime.text = FormatTime(displayTime);
        textCurrentPlayer.text = (CurrentTurnPlayerID == 0) ? "Black:" : "White:";
    }

    private string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    void EndGame()
    {
        this.enabled = false;
        PhotonNetwork.LeaveRoom();
        PhotonNetwork.LoadLevel("end");
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        if (GameSceneManager.Instance.myID == 0)
        {
            GameResult.winner = ChessColor.Black;
        }
        else
        {
            GameResult.winner = ChessColor.White;
        }

        if (PhotonNetwork.IsMasterClient)
        {
            PhotonNetwork.LoadLevel("end");
        }
    }
}
