using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameResult : MonoBehaviour
{
    public static ChessColor winner;
    void Awake() { DontDestroyOnLoad(this.gameObject); }
}
