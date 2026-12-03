using System.Collections;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.PS5;
using UnityEngine.InputSystem.PS5.ControllerSample;

public class Gamepad : MonoBehaviour
{
    public static Gamepad instance;
    PlayerInput pi;
    DualSenseGamepad pad;

    void Awake()
    {
        pi = GetComponent<PlayerInput>();
        instance = this;
    }

    void OnEnable()
    {
        InputSystem.onDeviceChange += OnDeviceChange;

        foreach (var d in InputSystem.devices)
            TryPair(d);
    }

    void OnDisable() => InputSystem.onDeviceChange -= OnDeviceChange;

    void OnDeviceChange(InputDevice device, InputDeviceChange change)
    {
        if (change == InputDeviceChange.Added || change == InputDeviceChange.Reconnected)
        {
            TryPair(device);
            pad = DualSenseGamepad.GetBySlotIndex(0);
        }

    }

    void TryPair(InputDevice device)
    {
        if (device.layout != "PS5DualSenseGamepad") return;
        if (pi.devices.Contains(device)) return;

        pi.SwitchCurrentControlScheme("PS5", device);
    }

    public DualSenseGamepad GetPad() 
    {
        return pad;
    }
}
