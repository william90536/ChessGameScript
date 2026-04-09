using Photon.Pun;
using UnityEngine.SceneManagement;

public class StartSceneManager : MonoBehaviourPunCallbacks
{
    public void onClickStart()
    {
        PhotonNetwork.AutomaticallySyncScene = true;
        PhotonNetwork.ConnectUsingSettings();
        print("click start");
    }

    public override void OnConnectedToMaster()
    {
        print("connected!");
        SceneManager.LoadScene("Lobby");
    }
}
