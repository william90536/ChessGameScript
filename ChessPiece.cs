using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System;

public enum ChessType { King, PrimeMinister, General, Governer, Gunner, Pawn };
//朕(King) 丞相(Prime Minister) 將軍(General) 刺史(Governer) 炮手(Gunner) 卒(Pawn)
public enum ChessColor { Black, White };

public class ChessPiece : MonoBehaviourPunCallbacks, IPunObservable, IPunInstantiateMagicCallback
{
    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            stream.SendNext(transform.position);
        }
        else
        {
            Vector3 receivedPosition = (Vector3)stream.ReceiveNext();
            transform.position = receivedPosition;
        }
    }

    public ChessType type;
    public ChessColor color;
    
    public BoardCreater boardCreater; // board(z,x) 實際座標(x,z)
    public List<Vector2> GetAvailableMove(string[,] board, int x, int z, ChessType type, ChessColor color)
    {
        List<Vector2> moves = new List<Vector2>();
        List<Vector2Int> tempMoves = new List<Vector2Int>();
        switch (type)
        {
            case ChessType.King:
                //can't move
                break;
            case ChessType.PrimeMinister:
                #region 第一版
                //for (int i = -1; i < 2; i++)
                //{
                //    for (int j = -2; j < 3; j++)
                //    {
                //        if (0 <= x + (3 * i) && x + (3 * i) <= 16 && 0 <= z + j && z + j <= 12 && (i != 0 || j != 0))
                //        {
                //            if (board[z + j, x + (3 * i)] != "n")
                //            {
                //                moves.Add(new Vector2(x + (3 * i), z + j));
                //            }
                //        }
                //    }
                //}
                #endregion
                for (int i = -1; i < 2; i += 2)
                {
                    for (int j = -1; j < 2; j++)
                    {
                        tempMoves.Add(new Vector2Int(x + j * 3, z + i * (2 - Math.Abs(j))));  
                    }
                }
                IsInRange(board, moves, tempMoves, color);

                break;
            case ChessType.General:
                for (int i = -1; i < 2; i += 2)
                {
                    for (int j = -1; j < 2; j++)
                    {
                        tempMoves.Add(new Vector2Int(x + i * 2*(2 - Math.Abs(j)), z + j * 2));
                    }
                }

                IsInRange(board, moves, tempMoves, color);
                break;
            case ChessType.Governer:
                int m = 1;
                for (int i = -1; i < 2; i += 2)
                {
                    while (0 <= x + 2 * m * i && x + 2 * m * i <= 16)
                    {
                        if (color == ChessColor.White)
                        {
                            if (board[z, x + 2 * m * i] == "W")
                            {
                                break;
                            }
                            else if (board[z, x + 2 * m * i] == "B")
                            {
                                tempMoves.Add(new Vector2Int(x + 2 *m * i, z));
                                break;
                            }
                        }
                        else
                        {
                            if (board[z, x + 2 * m * i] == "W")
                            {
                                tempMoves.Add(new Vector2Int(x + 2 * m * i, z));
                                break;
                            }
                            else if (board[z, x + 2 * m * i] == "B")
                            {
                                break;
                            }
                        }

                        tempMoves.Add(new Vector2Int(x + 2 * m * i, z));
                        m++;
                    }

                    m = 1;

                    while (0 <= x + m * i && x + m * i <= 16 && 0 <= z + m * i && z + m * i <= 12)
                    {
                        if (color == ChessColor.White)
                        {
                            if (board[z + m * i, x + m * i] == "W")
                            {
                                break;
                            }
                            else if (board[z + m * i, x + m * i] == "B")
                            {
                                tempMoves.Add(new Vector2Int(x + m * i, z + m * i));
                                break;
                            }
                        }
                        else
                        {
                            if (board[z + m * i, x + m * i] == "W")
                            {
                                tempMoves.Add(new Vector2Int(x + m * i, z + m * i));
                                break;
                            }
                            else if (board[z + m * i, x + m * i] == "B")
                            {
                                break;
                            }
                        }

                        tempMoves.Add(new Vector2Int(x + m * i, z + m * i));
                        m++;
                    }

                    m = 1;

                    while (0 <= x + m * i && x + m * i <= 16 && 0 <= z - m * i && z - m * i <= 12)
                    {
                        if (color == ChessColor.White)
                        {
                            if (board[z - m * i, x + m * i] == "W")
                            {
                                break;
                            }
                            else if (board[z - m * i, x + m * i] == "B")
                            {
                                tempMoves.Add(new Vector2Int(x + m * i, z - m * i));
                                break;
                            }
                        }
                        else
                        {
                            if (board[z - m * i, x + m * i] == "W")
                            {
                                tempMoves.Add(new Vector2Int(x + m * i, z - m * i));
                                break;
                            }
                            else if (board[z - m * i, x + m * i] == "B")
                            {
                                break;
                            }
                        }

                        tempMoves.Add(new Vector2Int(x + m * i, z - m * i));
                        m++;
                    }

                    m = 1;
                }

                    IsInRange(board, moves, tempMoves, color);
                break;
            case ChessType.Gunner:
                int l = 1;
                for(int i = -1; i < 2; i += 2)
                {
                    while (0 <= x + 2 * l * i&& x + 2 * l * i <= 16)
                    {
                        if (color == ChessColor.White)
                        {
                            if (board[z, x + 2 * l * i] == "W" || board[z, x + 2 * l * i] == "B")
                            {
                                int newX = x + 2 * l * i;
                                int j = 1;
                                while (0 <= newX + 2 * j * i && newX + 2 * j * i <= 16)
                                {
                                    if (board[z, newX + 2 * j * i] == "B")
                                    {
                                        tempMoves.Add(new Vector2Int(newX + 2 * j * i, z));
                                        break;
                                    }
                                    j++;
                                }
                                break;
                            }
                            else
                            {
                                tempMoves.Add(new Vector2Int(x + 2 * l * i, z));
                                l++;
                            }
                        }
                        else
                        {
                            if (board[z, x + 2 * l * i] == "W" || board[z, x + 2 * l * i] == "B")
                            {
                                int newX = x + 2 * l * i;
                                int j = 1;
                                while (0 <= newX + 2 * j * i && newX + 2 * j * i <= 16)
                                {
                                    if (board[z, newX + 2 * j * i] == "W")
                                    {
                                        tempMoves.Add(new Vector2Int(newX + 2 * j * i, z));
                                        break;
                                    }
                                    j++;
                                }
                                break;
                            }
                            else
                            {
                                tempMoves.Add(new Vector2Int(x + 2 * l * i, z));
                                l++;
                            }
                        }
                       
                       
                    }

                    l = 1;

                    while (0 <= x + l * i && x + l * i <= 16 && 0 <= z + l * i && z + l * i <= 12)
                    {
                        if (color == ChessColor.White)
                        {
                            if (board[z + l * i, x + l * i] == "W" || board[z + l * i, x + l * i] == "B")
                            {
                                int newX = x + l * i;
                                int newZ = z + l * i;
                                int j = 1;
                                while (0 <= newX + j * i && newX + j * i <= 16 && 0 <= newZ + j * i && newZ + j * i <= 12)
                                {
                                    if (board[newZ + j * i, newX + j * i] == "B")
                                    {
                                        tempMoves.Add(new Vector2Int(newX + j * i, newZ + j * i));
                                        break;
                                    }
                                    j++;
                                }
                                break;
                            }
                            else
                            {
                                tempMoves.Add(new Vector2Int(x + l * i, z + l * i));
                                l++;
                            }
                        }
                        else
                        {
                            if (board[z + l * i, x + l * i] == "W" || board[z + l * i, x + l * i] == "B")
                            {
                                int newX = x + l * i;
                                int newZ = z + l * i;
                                int j = 1;
                                while (0 <= newX + j * i && newX + j * i <= 16 && 0 <= newZ + j * i && newZ + j * i <= 12)
                                {
                                    if (board[newZ + j * i, newX + j * i] == "W")
                                    {
                                        tempMoves.Add(new Vector2Int(newX + j * i, newZ + j * i));
                                        break;
                                    }
                                    j++;
                                }
                                break;
                            }
                            else
                            {
                                tempMoves.Add(new Vector2Int(x + l * i, z + l * i));
                                l++;
                            }
                        }
                    }

                    l = 1;

                    while (0 <= x + l * i && x + l * i <= 16 && 0 <= z - l * i && z - l * i <= 12)
                    {
                        if (color == ChessColor.White)
                        {
                            if (board[z - l * i, x + l * i] == "W" || board[z - l * i, x + l * i] == "B")
                            {
                                int newX = x + l * i;
                                int newZ = z - l * i;
                                int j = 1;
                                while (0 <= newX + j * i && newX + j * i <= 16 && 0 <= newZ - j * i && newZ - j * i <= 12)
                                {
                                    if (board[newZ - j * i, newX + j * i] == "B")
                                    {
                                        tempMoves.Add(new Vector2Int(newX + j * i, newZ - j * i));
                                        break;
                                    }
                                    j++;
                                }
                                break;
                            }
                            else
                            {
                                tempMoves.Add(new Vector2Int(x + l * i, z - l * i));
                                l++;
                            }
                        }
                        else
                        {
                            if (board[z - l * i, x + l * i] == "W" || board[z - l * i, x + l * i] == "B")
                            {
                                int newX = x + l * i;
                                int newZ = z - l * i;
                                int j = 1;
                                while (0 <= newX + j * i && newX + j * i <= 16 && 0 <= newZ - j * i && newZ - j * i <= 12)
                                {
                                    if (board[newZ - j * i, newX + j * i] == "W")
                                    {
                                        tempMoves.Add(new Vector2Int(newX + j * i, newZ - j * i));
                                        break;
                                    }
                                    j++;
                                }
                                break;
                            }
                            else
                            {
                                tempMoves.Add(new Vector2Int(x + l * i, z - l * i));
                                l++;
                            }
                        }
                    }

                    l = 1;
                }
                
                IsInRange(board, moves, tempMoves, color);
                #region
                //for (int i = 0; i < 17; i++)
                //{
                //    for (int j = 0; j < 13; j++)
                //    {
                //        if (i + j == sum1 || i - j == det1)
                //        {
                //            tempMoves.Add(new Vector2Int(i, j));
                //        }
                //    }
                //    tempMoves.Add(new Vector2Int(i, z)); //橫排
                //    tempMoves.Remove(new Vector2Int(x, z));
                //}

                //IsInRange(board, moves, tempMoves);
                #endregion
                break;
            case ChessType.Pawn:
                for (int i = -1; i < 2; i += 2) //-1, 1
                {
                    for (int j = -1; j < 2; j++) //-1, 0, 1
                    {
                        tempMoves.Add(new Vector2Int(x + i * (2 - Math.Abs(j)), z + j));    
                    }
                }

                IsInRange(board, moves, tempMoves, color);
                break;
        }

        return moves;
    }
    private void IsInRange(string[,] board, List<Vector2> moves, List<Vector2Int> tempMoves, ChessColor color)
    {
        foreach (Vector2Int tempMove in tempMoves)
        {
            if (0 <= tempMove.x && tempMove.x <= 16 && 0 <= tempMove.y && tempMove.y <= 12)
            {
                if (board[tempMove.y, tempMove.x] != "n")
                {
                    if(color == ChessColor.Black)
                    {
                        if(board[tempMove.y, tempMove.x] != "B")
                        {
                            moves.Add(tempMove);
                        }
                    }
                    else
                    {
                        if (board[tempMove.y, tempMove.x] != "W")
                        {
                            moves.Add(tempMove);
                        }
                    }
                }
            }
        }
    }
    public void ClearHighlights()
    {
        for (int y = 0; y < 13; y++)
        {
            for (int x = 0; x < 17; x++)
            {
                GameObject tile = BoardCreater.gridObjects[y, x];
                if (tile != null)
                {
                    tile.transform.gameObject.SetActive(false);
                }
            }
        }
    }

    public void HighlightMoves(List<Vector2> moves)
    {
        foreach (Vector2 move in moves)
        {
            int x = (int)move.x;
            int y = (int)move.y;

            GameObject tile = BoardCreater.gridObjects[12-y, x];
            if (tile != null)
            {
                tile.transform.gameObject.SetActive(true);
            }
        }
    }


    [PunRPC]
    public void DestroyPiece()
    {
        object[] data = this.photonView.InstantiationData;
        ChessType thisType = (ChessType)data[0];
        ChessColor thisColor = (ChessColor)data[1];
        PhotonNetwork.Destroy(this.gameObject);

        if (thisType == ChessType.King)
        {
            if(thisColor == ChessColor.Black)
            {
                GameResult.winner = ChessColor.White;
            }
            else
            {
                GameResult.winner = ChessColor.Black;
            }
            SceneManager.LoadScene("end");
        }
    
    }

    [PunRPC]
    public void SyncMovePiece(Vector3 newPosition, ChessColor color, int oldX, int oldZ, int targetX, int targetZ)
    {
        Vector3 targetPosition = new Vector3(newPosition.x, 0, newPosition.z);
        transform.position = targetPosition;

        if(color == ChessColor.White)
        {
            BoardCreater.board[targetZ, targetX] = "W";
            BoardCreater.board[oldZ, oldX] = ".";
        }
        else
        {
            BoardCreater.board[targetZ, targetX] = "B";
            BoardCreater.board[oldZ, oldX] = ".";
        }
    }

    private new PhotonView photonView;
    private void Awake()
    {
        photonView = GetComponent<PhotonView>();
    }

    public void SetUp(ChessType newType, ChessColor newColor)
    {
        type = newType;
        color = newColor;

        int x = Mathf.RoundToInt(transform.position.x / 150f);
        int z = 12 - (Mathf.RoundToInt(transform.position.z / (1.414f * 150f)));
        BoardCreater.board[z, x] = (newColor == ChessColor.White) ? "W" : "B";

        ShowModel(newType, newColor);
    }

    void ShowModel(ChessType type, ChessColor color)
    {
        foreach(Transform child in this.transform)
        {
            string modelName = child.name;

            bool showModel = false;
            if(modelName.Contains(type.ToString()) && modelName.Contains(color.ToString()))
            {
                showModel = true;
            }

            child.gameObject.SetActive(showModel);
        }
    }

    public void OnPhotonInstantiate(PhotonMessageInfo info)
    {
        Debug.Log("OnPhotonInstantiate called. Initializing chess piece.");
        if (info.photonView.InstantiationData != null)
        {
            object[] data = info.photonView.InstantiationData;
            ChessType newType = (ChessType)data[0];
            ChessColor newColor = (ChessColor)data[1];

            SetUp(newType, newColor);
        }
    }

}
