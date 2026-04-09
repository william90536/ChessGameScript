using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Text;

public class RoomManager : MonoBehaviourPunCallbacks
{
    // Start is called before the first frame update
    [SerializeField] TMP_Text textRoomName;
    [SerializeField] TMP_Text textPlayerList;
    [SerializeField] Button buttonStartGame;
    [SerializeField] TMP_Text buttonStartGameText;
    [SerializeField] Button buttonLeaveRoom;
    [SerializeField] int PlayerLimit = 1;
    bool isReady = false;
    void Start()
    {
        isReady = false;

        if (PhotonNetwork.CurrentRoom == null)
        {
            SceneManager.LoadScene("Lobby");
        }
        else
        {
            ExitGames.Client.Photon.Hashtable props = new ExitGames.Client.Photon.Hashtable();
            props.Add("IsReady", isReady);
            PhotonNetwork.LocalPlayer.SetCustomProperties(props);

            textRoomName.text = PhotonNetwork.CurrentRoom.Name;
            UpdatePlayerList();
        }

        
    }

    void Update()
    {
        if (PhotonNetwork.IsMasterClient)
        {
            buttonStartGameText.text = "Start";
        }
        else
        {
            buttonStartGameText.text = (isReady) ? "Ready" : "Ready?";
        }
        buttonStartGame.interactable = (PhotonNetwork.IsMasterClient) ? CheckAllPlayersReady() : true;
    }

    public override void OnMasterClientSwitched(Player newMasterClient)
    {
        buttonStartGame.interactable = PhotonNetwork.IsMasterClient;
    }

    public void UpdatePlayerList()
    {
        StringBuilder sb = new StringBuilder();
        foreach (var kvp in PhotonNetwork.CurrentRoom.Players)
        {
            sb.AppendLine(">>" + kvp.Value.NickName);
        }
        textPlayerList.text = sb.ToString();
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        isReady = false;
        UpdatePlayerList();
    }

    public override void OnPlayerLeftRoom(Player newPlayer)
    {
        buttonStartGame.interactable = PhotonNetwork.IsMasterClient && (PhotonNetwork.CurrentRoom.PlayerCount == PlayerLimit);
        UpdatePlayerList();

    }

    public void OnClickLeaveRoom()
    {
        PhotonNetwork.LeaveRoom();
    }

    public void OnClickStartGame()
    {
        if (PhotonNetwork.IsMasterClient)
        {
            PhotonNetwork.CurrentRoom.IsOpen = false;
            PhotonNetwork.CurrentRoom.IsVisible = false;
            PhotonNetwork.LoadLevel("GameScene");
        }
        else
        {
            isReady = !isReady;
            ExitGames.Client.Photon.Hashtable props = new ExitGames.Client.Photon.Hashtable();
            props.Add("IsReady", isReady);
            PhotonNetwork.LocalPlayer.SetCustomProperties(props);
        }
        
    }

    public override void OnPlayerPropertiesUpdate(Player targetPlayer, ExitGames.Client.Photon.Hashtable changedProps)
    {
        if (targetPlayer.IsLocal && changedProps.ContainsKey("IsReady"))
        {
            isReady = (bool)changedProps["IsReady"];
        }
    }

    private bool CheckAllPlayersReady()
    {
        if (PhotonNetwork.CurrentRoom.PlayerCount < 2) return false;

        foreach (Player p in PhotonNetwork.PlayerList)
        {
            if (p.IsMasterClient) continue;

            if (p.CustomProperties.TryGetValue("IsReady", out object ready))
            {
                if (!(bool)ready) return false;
            }
            else
            {
                return false;
            }
        }
        return true;
    }

    public override void OnLeftRoom()
    {
        SceneManager.LoadScene("Lobby");
    }
}

