using UnityEngine;
using UnityEngine.InputSystem.PS5;

public class ControllerGyro : MonoBehaviour
{
    [SerializeField] RectTransform pointer;

    Canvas canvas;
    Camera cam;
    DualSenseGamepad vibrationConfiguredFor;
    Vector3 pointerDirection = Vector3.forward;
    Ray aimRay;
    bool hasAim;

    static DualSenseGamepad GetPad() =>
        Gamepad.instance != null ? Gamepad.instance.GetPad() : null;

    void Start()
    {
        cam = Camera.main;
        if (pointer != null)
            canvas = pointer.GetComponentInParent<Canvas>()?.rootCanvas;
    }

    void Update()
    {
        hasAim = false;

        if (pointer == null) return;
        if (cam == null) cam = Camera.main;
        if (cam == null) return;
        if (canvas == null) canvas = pointer.GetComponentInParent<Canvas>()?.rootCanvas;
        if (canvas == null) return;

        var pad = GetPad();
        if (pad == null) return;

        if (vibrationConfiguredFor != pad)
        {
            pad.SetVibrationMode(VibrationMode.Advanced);
            vibrationConfiguredFor = pad;
        }

        if (pad.aButton.wasPressedThisFrame)
            pad.ResetOrientation();

        pointerDirection = cam.transform.rotation * (pad.orientation.value * Vector3.forward);

        Vector3 screenPos = cam.WorldToScreenPoint(cam.transform.position + pointerDirection * 100f);

        bool inFront = screenPos.z > 0f;
        pointer.gameObject.SetActive(inFront);
        if (!inFront) return;

        Camera uiCam = null;
        if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            uiCam = canvas.worldCamera != null ? canvas.worldCamera : cam;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            (RectTransform)pointer.parent, screenPos, uiCam, out Vector2 local);
        pointer.anchoredPosition = local;

        Vector2 drawnScreenPos = RectTransformUtility.WorldToScreenPoint(uiCam, pointer.position);
        aimRay = cam.ScreenPointToRay(drawnScreenPos);
        hasAim = true;
    }

    public bool TryGetAimRay(out Ray ray)
    {
        ray = aimRay;
        return hasAim;
    }

    public Vector3 GetPointerDirection() => pointerDirection;
}