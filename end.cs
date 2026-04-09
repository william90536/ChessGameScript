using Photon.Pun;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class end : MonoBehaviour
{
    [SerializeField] TMP_Text textWinOrLose;
    [SerializeField] Button buttonBack;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log(GameResult.winner);
        if(GameResult.winner == ChessColor.Black)
        {
            if (GameSceneManager.Instance.myID == 0)
            {
                textWinOrLose.text = "Victory";
                PhotonNetwork.LeaveRoom();
            }
            else
            {
                textWinOrLose.text = "Defeat";
                PhotonNetwork.LeaveRoom();
            }
        }
        else
        {
            if (GameSceneManager.Instance.myID == 0)
            {
                textWinOrLose.text = "Defeat";
                PhotonNetwork.LeaveRoom();
            }
            else
            {
                textWinOrLose.text = "Victory";
                PhotonNetwork.LeaveRoom();

            }
        }
    }

    public void onClickBack()
    {
        
        SceneManager.LoadScene("Lobby");
    }



    // Update is called once per frame
    void Update()
    {
        
    }
}
