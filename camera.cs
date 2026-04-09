using UnityEngine;
using Cinemachine;

public class FreeLookController : MonoBehaviour
{
    private CinemachineFreeLook freeLook;
    public static FreeLookController Instance;

    [SerializeField] float times = 50f;
    void Start()
    {
        Instance = this;
        freeLook = GetComponent<CinemachineFreeLook>();
    }

    void Update()
    {
        if (Input.GetMouseButton(1))
        {
            freeLook.m_XAxis.m_InputAxisValue = Input.GetAxis("Mouse X");
            
        }
        else
        {
            freeLook.m_XAxis.m_InputAxisValue = 0;
            freeLook.m_YAxis.m_InputAxisValue = 0;
        }

        
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        freeLook.m_YAxis.m_InputAxisValue = scroll * times;
    }

    public void WhiteCameraRotate()
    {
        
        if (GameSceneManager.Instance.myID == 1)
        {
            freeLook.m_XAxis.Value += 180f;
        }
    }
}