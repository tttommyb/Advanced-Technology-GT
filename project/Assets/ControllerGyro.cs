using System.Collections;
using UnityEngine;

public class ControllerGyro : MonoBehaviour
{
    Vector3 startRot;
    [SerializeField] RectTransform pointer;
    [SerializeField] AudioSource vibrationSource;
    GameObject currentTarget = null;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startRot = transform.eulerAngles;
    }

    // Update is called once per frame
    void Update()
    {
        var pad = UnityEngine.InputSystem.PS5.DualSenseGamepad.GetBySlotIndex(0);
        pad.SetVibrationMode(UnityEngine.InputSystem.PS5.VibrationMode.Advanced);
        transform.eulerAngles = pad.orientation.value.eulerAngles + startRot;
        Vector3 targetForward = pad.orientation.value * Vector3.forward;
        pointer.localPosition = targetForward.normalized * 1000.0f;
        if (pad.aButton.wasPressedThisFrame) 
        {
            pad.ResetOrientation();
        }

        var effect = new UnityEngine.InputSystem.PS5.TriggerEffectParam(UnityEngine.InputSystem.PS5.TriggerEffectMask.L2 | UnityEngine.InputSystem.PS5.TriggerEffectMask.R2);

        effect.right.mode = UnityEngine.InputSystem.PS5.TriggerEffectMode.Weapon;
        effect.right.weapon.startPosition = 2;
        effect.right.weapon.endPosition = 8;
        effect.right.weapon.strength = 8;


        RaycastHit hit;
        if(Physics.Raycast(Camera.main.transform.position, targetForward, out hit, 1000.0f,LayerMask.GetMask("Interactable"))) 
        {
            if(currentTarget == null) 
            {
                currentTarget = hit.collider.gameObject;
                vibrationSource.gamepadSpeakerOutputType = GamepadSpeakerOutputType.Vibration;
                vibrationSource.panStereo = 0f;
                vibrationSource.PlayOnGamepad(pad.slotIndex);
                pad.SetTriggerEffect(effect);

            }

            if (pad.rightTrigger.isPressed) 
            {
                hit.collider.gameObject.SetActive(false);
                StartCoroutine(Respawn(hit.collider.gameObject));
            }
        }
        else
        {
            currentTarget = null;
            effect.right.weapon.strength = 0;
            pad.SetTriggerEffect(effect);
        }
    }

    private IEnumerator Respawn(GameObject gameObject) 
    {
        yield return new WaitForSeconds(2f);

        gameObject.SetActive(true);


    }
}
