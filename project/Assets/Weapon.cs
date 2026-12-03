using NUnit.Framework.Internal;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.PS5;
using UnityEngine.InputSystem.PS5.ControllerSample;
using UnityEngine.UI;

public class Weapon : MonoBehaviour
{
    enum WeaponType { PISTOL, SMG, RIFLE, BOW, SHOTGUN }
    [SerializeField] List<Sprite> weaponIcons;
    [SerializeField] Image icon;
    
    private TriggerEffectParam triggerEffect;
    private float lastFireTime;
    int currentWeaponSlot;
    WeaponType currentWeaponType;
    ControllerGyro gyro;
    bool bowFullyDrawn;
    bool triggerHeld;

    private void Awake()
    {
        gyro = GetComponent<ControllerGyro>();
        SetTriggerEffectWeapon(3);

    }
    // Update is called once per frame
    void Update()
    {
       
    }

    private void Fire() 
    {
        
    }

    public void OnShootPressed(InputAction.CallbackContext context)
    {
        float v = context.canceled ? 0f : context.ReadValue<float>();

        if (currentWeaponType == WeaponType.BOW)
        {
            if (v >= 0.95f && !bowFullyDrawn)
            {
                bowFullyDrawn = true;
                SetTriggerEffectFeedback(8, 0);        // max resistance from rest: kicks the trigger back
                Fire();                                // raycast + respawn code goes in Fire()
            }
            else if (v < 0.2f && bowFullyDrawn)
            {
                bowFullyDrawn = false;
                SetTriggerEffectSloped(1, 8, 4, 9);    // re-arm the draw ramp
            }
            return;
        }

        // Other weapons: fire once per pull
        if (v >= 0.5f && !triggerHeld) { triggerHeld = true; Fire(); }
        else if (v < 0.5f) triggerHeld = false;
    }

    private void SetTriggerEffectWeapon(int strength = 0, int startPos = 2, int endPos = 8) 
    {
        if (Gamepad.instance.GetPad() != null)
        {

            var effect = new TriggerEffectParam(TriggerEffectMask.L2 | TriggerEffectMask.R2);
            effect.right.mode = TriggerEffectMode.Weapon;

            effect.right.weapon.strength = (byte)strength;
            effect.right.weapon.startPosition = (byte)startPos;
            effect.right.weapon.endPosition = (byte)endPos;

            Gamepad.instance.GetPad().SetTriggerEffect(effect);
        }
    }

    private void SetTriggerEffectSloped(int startStrength = 1,int endStrength = 8, int startPos = 2, int endPos = 9) 
    {
        if (Gamepad.instance.GetPad() != null)
        {
            startPos = Mathf.Clamp(startPos, 0, 8);
            endPos = Mathf.Clamp(endPos, startPos + 1, 9); 
            startStrength = Mathf.Clamp(startStrength, 1, 8);
            endStrength = Mathf.Clamp(endStrength, 1, 8);

            var effect = new TriggerEffectParam(TriggerEffectMask.L2 | TriggerEffectMask.R2);
            effect.right.mode = TriggerEffectMode.SlopeFeedback;

            effect.right.slopeFeedback.startStrength = (byte)startStrength;
            effect.right.slopeFeedback.endStrength = (byte)endStrength;
            effect.right.slopeFeedback.startPosition = (byte)startPos;
            effect.right.slopeFeedback.endPosition = (byte)endPos;

            Gamepad.instance.GetPad().SetTriggerEffect(effect);
           
        }
    }

    private void SetTriggerEffectFeedback(int strength = 8, int position = 0)
    {
        if (Gamepad.instance.GetPad() != null)
        {

            var effect = new TriggerEffectParam(TriggerEffectMask.L2 | TriggerEffectMask.R2);
            effect.right.mode = TriggerEffectMode.Feedback;

            effect.right.feedback.position = (byte)position;
            effect.right.feedback.strength = (byte)strength;

            Gamepad.instance.GetPad().SetTriggerEffect(effect);
        }
    }

    public void OnChangeWeapon(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        bowFullyDrawn = false;
        int step = Mathf.RoundToInt(context.ReadValue<Vector2>().x);
        if (step == 0) return;

        currentWeaponSlot = ((currentWeaponSlot + step) % 5 + 5) % 5;
        currentWeaponType = (WeaponType)currentWeaponSlot;
        icon.sprite = weaponIcons[currentWeaponSlot];

        switch (currentWeaponType)
        {
            case (WeaponType.PISTOL):
                SetTriggerEffectWeapon(3);
                break;
            case (WeaponType.SMG):
                SetTriggerEffectWeapon();
                break;
            case (WeaponType.RIFLE):
                SetTriggerEffectWeapon();
                break;
            case (WeaponType.BOW):
                SetTriggerEffectSloped(1, 8, 4, 9);
              
                break;
            case (WeaponType.SHOTGUN):
                SetTriggerEffectWeapon();

                break;

        }
    }

    private IEnumerator Respawn(GameObject gameObject)
    {
        yield return new WaitForSeconds(2f);

        gameObject.SetActive(true);


    }
}

