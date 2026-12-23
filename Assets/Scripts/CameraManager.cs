
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class CameraManager : MonoBehaviour
{
    [Header("部屋のカメラ")]
    [SerializeField] private Camera[] cameras;

    [Header("現在カメラ")]
    [SerializeField] private TextMeshProUGUI CameraNum;

    [Header("入力アクション")]
    [SerializeField] private InputActionReference camera1;
    [SerializeField] private InputActionReference camera2;
    [SerializeField] private InputActionReference camera3;
    [SerializeField] private InputActionReference camera4;

    private bool isObserving = false;

    private void OnEnable()
    {
        camera1.action.Enable();
        camera2.action.Enable();
        camera3.action.Enable();
        camera4.action.Enable();
    }

    private void OnDisable()
    {
        camera1.action.Disable();
        camera2.action.Disable();
        camera3.action.Disable();
        camera4.action.Disable();
    }

    private void Start()
    {
        // 最初は部屋のカメラをすべてOFF
        SetObservationMode(false);
    }

    private void Update()
    {
        if (!isObserving)
            return;

        if (camera1.action.WasPressedThisFrame())
            ChangeCamera(0);

        if (camera2.action.WasPressedThisFrame())
            ChangeCamera(1);

        if (camera3.action.WasPressedThisFrame())
            ChangeCamera(2);

        if (camera4.action.WasPressedThisFrame())
            ChangeCamera(3);
    }

    // 観察モードの切り替え
    public void SetObservationMode(bool active)
    {
        isObserving = active;

        if (!active)
        {
            foreach (Camera cam in cameras)
            {
                if (cam != null)
                    cam.enabled = false;
            }

            CameraNum.text = "";
        }
        else
        {
            ChangeCamera(0);
        }
    }

    // カメラ切り替え
    private void ChangeCamera(int index)
    {
        if (index < 0 || index >= cameras.Length)
            return;

        for (int i = 0; i < cameras.Length; i++)
        {
            cameras[i].enabled = (i == index);
        }

        CameraNum.text = "Room0" + (index + 1);
    }
}
