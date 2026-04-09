using UnityEngine;

public class BoardCreater : MonoBehaviour
{
    float xspace = 150f;
    float zspace = 1.414f * 150f;
    public static string[,] board =  {
                              {"n", "n", "n", "n", "n", "n", ".", "n", ".", "n", ".", "n", "n", "n", "n", "n", "n"},
                              {"n", "n", "n", "n", "n", ".", "n", ".", "n", ".", "n", ".", "n", "n", "n", "n", "n"},
                              {"n", "n", "n", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", "n", "n", "n"},
                              {"n", "n", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", "n", "n"},
                              {"n", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", "n"},
                              {"n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n"},
                              {".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", "."},
                              {"n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n"},
                              {"n", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", "n"},
                              {"n", "n", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", "n", "n"},
                              {"n", "n", "n", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", "n", "n", "n"},
                              {"n", "n", "n", "n", "n", ".", "n", ".", "n", ".", "n", ".", "n", "n", "n", "n", "n"},
                              {"n", "n", "n", "n", "n", "n", ".", "n", ".", "n", ".", "n", "n", "n", "n", "n", "n"},
                              };
    // board(z,x) ¹ê»Ú®y¼Ð(x,z)
    // Start is called before the first frame update
    public static GameObject[,] gridObjects = new GameObject[13, 17];
    public GameObject ringPrefab;

    void CreatBoard()
    {
        for(int i=0; i<13; i++) 
        {
            for(int j=0; j<17; j++)
            {
                if (board[i, j] == ".")
                {
                    GameObject tile = Instantiate(ringPrefab, new Vector3(j * xspace, 20, i * zspace), Quaternion.Euler(90, 0, 0));
                    gridObjects[i, j] = tile;

                    tile.transform.gameObject.SetActive(false);
                     
                }
            }
        }
        
    }

    void Awake()
    {
        board = new string[,] {
            {"n", "n", "n", "n", "n", "n", ".", "n", ".", "n", ".", "n", "n", "n", "n", "n", "n"},
            {"n", "n", "n", "n", "n", ".", "n", ".", "n", ".", "n", ".", "n", "n", "n", "n", "n"},
            {"n", "n", "n", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", "n", "n", "n"},
            {"n", "n", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", "n", "n"},
            {"n", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", "n"},
            {"n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n"},
            {".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", "."},
            {"n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n"},
            {"n", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", "n"},
            {"n", "n", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", "n", "n"},
            {"n", "n", "n", "n", ".", "n", ".", "n", ".", "n", ".", "n", ".", "n", "n", "n", "n"},
            {"n", "n", "n", "n", "n", ".", "n", ".", "n", ".", "n", ".", "n", "n", "n", "n", "n"},
            {"n", "n", "n", "n", "n", "n", ".", "n", ".", "n", ".", "n", "n", "n", "n", "n", "n"}
        };
        CreatBoard();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
