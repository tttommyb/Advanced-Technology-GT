using System.Collections;
using UnityEngine;

public class ControllerGyro : MonoBehaviour
{
    Vector3 startRot;
    [SerializeField] RectTransform pointer;
    [SerializeField] AudioSource vibrationSource;
    GameObject currentTarget = null;
    Vector3 pointerDirection;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startRot = transform.eulerAngles;
    }

    // Update is called once per frame
    void Update()
    {

        Gamepad.instance.GetPad().SetVibrationMode(UnityEngine.InputSystem.PS5.VibrationMode.Advanced);
        transform.eulerAngles = Gamepad.instance.GetPad().orientation.value.eulerAngles + startRot;
        pointerDirection = Gamepad.instance.GetPad().orientation.value * Vector3.forward;
        pointer.localPosition = pointerDirection.normalized * 1000.0f;
        if (Gamepad.instance.GetPad().aButton.wasPressedThisFrame) 
        {
            Gamepad.instance.GetPad().ResetOrientation();
        }

    }

    public Vector3 GetPointerDirection() 
    {
        return pointerDirection;
    }

    
}
