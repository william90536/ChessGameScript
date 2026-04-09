using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class GameSceneManager : MonoBehaviourPunCallbacks
{
    public static GameSceneManager Instance;
    public GameObject chessPiecePrefab;
    public BoardCreater boardCreater;
    public int myID;

    void Awake() => Instance = this;

    void Start()
    {
        if (PhotonNetwork.InRoom)
        {
            InitGame();
        }
    }

    public void InitGame()
    {
        DecideSides();
        TurnManager.Instance.SwitchTurn();
    }

    public void DecideSides()
    {
        if (PhotonNetwork.IsMasterClient)
        {
            int rand = Random.Range(0, 2);
            ExitGames.Client.Photon.Hashtable props = new ExitGames.Client.Photon.Hashtable();
            props.Add("RandResult", rand);
            PhotonNetwork.CurrentRoom.SetCustomProperties(props);

        }
    }

    public override void OnRoomPropertiesUpdate(ExitGames.Client.Photon.Hashtable propertiesThatChanged)
    {

        if (propertiesThatChanged.ContainsKey("RandResult")) 
        {
            int dice = (int)propertiesThatChanged["RandResult"];
            myID = ApplyID(dice);
            CreatePieces(myID);
            FreeLookController.Instance.WhiteCameraRotate();

        }
    }
    
    int ApplyID(int dice)
    {
        if(dice == 0)
        {
            if (PhotonNetwork.IsMasterClient)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }
        else
        {
            if (PhotonNetwork.IsMasterClient)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }
    }

    void CreatePieces(int myID)
    {
        if(myID == 1)
        {
            Quaternion whiteRotation = Quaternion.identity;
            object[] whiteKingData1 = new object[] { ChessType.King, ChessColor.White };
            PhotonNetwork.Instantiate(chessPiecePrefab.name, new Vector3(1200, 0, 2545.2f), whiteRotation, 0, whiteKingData1);

            object[] whitePrimeMinisterData1 = new object[] { ChessType.PrimeMinister, ChessColor.White };
            PhotonNetwork.Instantiate(chessPiecePrefab.name, new Vector3(750, 0, 2333.1f), whiteRotation, 0, whitePrimeMinisterData1);

            object[] whiteGeneralData1 = new object[] { ChessType.General, ChessColor.White };
            PhotonNetwork.Instantiate(chessPiecePrefab.name, new Vector3(900, 0, 2121f), whiteRotation, 0, whiteGeneralData1);

            object[] whiteGovernerData1 = new object[] { ChessType.Governer, ChessColor.White };
            PhotonNetwork.Instantiate(chessPiecePrefab.name, new Vector3(1050, 0, 1908.9f), whiteRotation, 0, whiteGovernerData1);

            object[] whiteGunnerData1 = new object[] { ChessType.Gunner, ChessColor.White };
            PhotonNetwork.Instantiate(chessPiecePrefab.name, new Vector3(1050, 0, 2333.1f), whiteRotation, 0, whiteGunnerData1);

            object[] whitePawnData1 = new object[] { ChessType.Pawn, ChessColor.White };
            PhotonNetwork.Instantiate(chessPiecePrefab.name, new Vector3(900, 0, 1696.8f), whiteRotation, 0, whitePawnData1);

            object[] whitePrimeMinisterData2 = new object[] { ChessType.PrimeMinister, ChessColor.White };
            PhotonNetwork.Instantiate(chessPiecePrefab.name, new Vector3(1650, 0, 2333.1f), whiteRotation, 0, whitePrimeMinisterData2);

            object[] whiteGeneralData2 = new object[] { ChessType.General, ChessColor.White };
            PhotonNetwork.Instantiate(chessPiecePrefab.name, new Vector3(1500, 0, 2121f), whiteRotation, 0, whiteGeneralData2);

            object[] whiteGovernerData2 = new object[] { ChessType.Governer, ChessColor.White };
            PhotonNetwork.Instantiate(chessPiecePrefab.name, new Vector3(1350, 0, 1908.9f), whiteRotation, 0, whiteGovernerData2);

            object[] whiteGunnerData2 = new object[] { ChessType.Gunner, ChessColor.White };
            PhotonNetwork.Instantiate(chessPiecePrefab.name, new Vector3(1350, 0, 2333.1f), whiteRotation, 0, whiteGunnerData2);

            object[] whitePawnData2 = new object[] { ChessType.Pawn, ChessColor.White };
            PhotonNetwork.Instantiate(chessPiecePrefab.name, new Vector3(1500, 0, 1696.8f), whiteRotation, 0, whitePawnData2);
        }
        else if(myID == 0)
        {
            Quaternion blackRotation = Quaternion.Euler(0, 180, 0);
            object[] blackKingData1 = new object[] { ChessType.King, ChessColor.Black };
            PhotonNetwork.Instantiate(chessPiecePrefab.name, new Vector3(1200, 0, 0f), blackRotation, 0, blackKingData1);

            object[] blackPrimeMinisterData1 = new object[] { ChessType.PrimeMinister, ChessColor.Black };
            PhotonNetwork.Instantiate(chessPiecePrefab.name, new Vector3(750, 0, 212.1f), blackRotation, 0, blackPrimeMinisterData1);

            object[] blackGeneralData1 = new object[] { ChessType.General, ChessColor.Black };
            PhotonNetwork.Instantiate(chessPiecePrefab.name, new Vector3(900, 0, 424.2f), blackRotation, 0, blackGeneralData1);

            object[] blackGovernerData1 = new object[] { ChessType.Governer, ChessColor.Black };
            PhotonNetwork.Instantiate(chessPiecePrefab.name, new Vector3(1050, 0, 636.3f), blackRotation, 0, blackGovernerData1);

            object[] blackGunnerData1 = new object[] { ChessType.Gunner, ChessColor.Black };
            PhotonNetwork.Instantiate(chessPiecePrefab.name, new Vector3(1050, 0, 212.1f), blackRotation, 0, blackGunnerData1);

            object[] blackPawnData1 = new object[] { ChessType.Pawn, ChessColor.Black };
            PhotonNetwork.Instantiate(chessPiecePrefab.name, new Vector3(900, 0, 848.4f), blackRotation, 0, blackPawnData1);

            object[] blackPrimeMinisterData2 = new object[] { ChessType.PrimeMinister, ChessColor.Black };
            PhotonNetwork.Instantiate(chessPiecePrefab.name, new Vector3(1650, 0, 212.1f), blackRotation, 0, blackPrimeMinisterData2);

            object[] blackGeneralData2 = new object[] { ChessType.General, ChessColor.Black };
            PhotonNetwork.Instantiate(chessPiecePrefab.name, new Vector3(1500, 0, 424.2f), blackRotation, 0, blackGeneralData2);

            object[] blackGovernerData2 = new object[] { ChessType.Governer, ChessColor.Black };
            PhotonNetwork.Instantiate(chessPiecePrefab.name, new Vector3(1350, 0, 636.3f), blackRotation, 0, blackGovernerData2);

            object[] blackGunnerData2 = new object[] { ChessType.Gunner, ChessColor.Black };
            PhotonNetwork.Instantiate(chessPiecePrefab.name, new Vector3(1350, 0, 212.1f), blackRotation, 0, blackGunnerData2);

            object[] blackPawnData2 = new object[] { ChessType.Pawn, ChessColor.Black };
            PhotonNetwork.Instantiate(chessPiecePrefab.name, new Vector3(1500, 0, 848.4f), blackRotation, 0, blackPawnData2);
        }
        

        
    }

    private bool isSelected = false;
    private ChessPiece selectedPiece = null;
    int oldX,oldZ;
    List<Vector2> availableMoves;
    public Vector3 position;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {

            if (!TurnManager.Instance.IsMyTurn())
            {
                return;
            }

            if (!isSelected)
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit))
                {

                    ChessPiece piece = hit.collider.GetComponentInParent<ChessPiece>();
                    if(piece != null)
                    {
                        ChessColor myColor = (myID == 1) ? ChessColor.White : ChessColor.Black;

                        if (piece.color == myColor)
                        {
                            position = piece.transform.position;
                            int x = Mathf.RoundToInt(position.x / 150f);
                            int z = 12 - (Mathf.RoundToInt(position.z / (1.414f * 150f)));

                            availableMoves = piece.GetAvailableMove(BoardCreater.board, x, z, piece.type, piece.color);
                            foreach (Vector2 a in availableMoves)
                            {
                                Debug.Log(a);
                            }
                            piece.HighlightMoves(availableMoves);
                            selectedPiece = piece;
                            oldX = x;
                            oldZ = z;
                            isSelected = true;
                        }
                    }
                    
                }
            }
            else
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit))
                {
                    GameObject clickedObject = hit.collider.gameObject;
                    Vector3 targetPosition = clickedObject.transform.position;
                    int x = Mathf.RoundToInt(targetPosition.x / 150f);
                    int z = 12 - (Mathf.RoundToInt(targetPosition.z / (1.414f * 150f)));
                    if (availableMoves.Contains(new Vector2Int(x, z)))
                    {
                        if (clickedObject.name == "chess(Clone)")
                        {
                            ChessPiece targetPiece = clickedObject.GetComponentInParent<ChessPiece>();
                            if(targetPiece.color != selectedPiece.color)
                            {
                                targetPiece.photonView.RPC("DestroyPiece", RpcTarget.All);
                                selectedPiece.photonView.RPC("SyncMovePiece", RpcTarget.AllBuffered, targetPosition, selectedPiece.color, oldX, oldZ, x, z);
                                selectedPiece.ClearHighlights();
                                TurnManager.Instance.SwitchTurn();
                            }
                            selectedPiece.ClearHighlights();

                        }
                        else
                        {
                            selectedPiece.photonView.RPC("SyncMovePiece", RpcTarget.AllBuffered, targetPosition, selectedPiece.color, oldX, oldZ, x, z);
                            selectedPiece.ClearHighlights();
                            TurnManager.Instance.SwitchTurn();
                        }
                        
                    }
                    else
                    {
                        selectedPiece.ClearHighlights();
                    }
                }
                else
                {
                    selectedPiece.ClearHighlights();
                }
                isSelected = false;
                
            }
        }
    }

}