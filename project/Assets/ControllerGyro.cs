using UnityEngine;

public class ControllerGyro : MonoBehaviour
{
    Vector3 startRot;
    [SerializeField] RectTransform pointer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startRot = transform.eulerAngles;
    }

    // Update is called once per frame
    void Update()
    {
        var pad = UnityEngine.InputSystem.PS5.DualSenseGamepad.GetBySlotIndex(0);
        transform.eulerAngles = pad.orientation.value.eulerAngles + startRot;
        Vector3 targetForward = pad.orientation.value * Vector3.forward;
        pointer.localPosition = targetForward.normalized * 1000.0f;
        if (pad.xButton.isPressed) 
        {
            pad.ResetOrientation();
        }
    }
}
