using Cinemachine;
using UnityEngine;

public class FreeLookHold : MonoBehaviour
{
    private CinemachineFreeLook freeLook;

    private void Awake()
    {
        freeLook = GetComponent<CinemachineFreeLook>();

        // Bỏ tên trục để Cinemachine không tự đọc chuột
        freeLook.m_XAxis.m_InputAxisName = "";
        freeLook.m_YAxis.m_InputAxisName = "";
    }

    private void Update()
    {
        bool held = Input.GetMouseButton(0);

        freeLook.m_XAxis.m_InputAxisValue = held ? Input.GetAxis("Mouse X") : 0f;
        freeLook.m_YAxis.m_InputAxisValue = held ? Input.GetAxis("Mouse Y") : 0f;
    }
}