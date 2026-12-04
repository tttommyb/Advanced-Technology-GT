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
    enum WeaponType { PISTOL, SMG, RIFLE, BURST, SHOTGUN }
    [SerializeField] List<Sprite> weaponIcons;
    [SerializeField] Image icon;
    [SerializeField] LayerMask targetLayer;
    [SerializeField] List<AudioSource> weaponVibrations;
    [SerializeField] List<AudioSource> weaponSoundEffects;
    AudioSource currentVibrationSource;
    AudioSource currentAudioSource;
    
    private TriggerEffectParam triggerEffect;
    private float lastFireTime;
    int currentWeaponSlot;
    WeaponType currentWeaponType;
    ControllerGyro gyro;
    bool isBurstFull;
    bool triggerHeld;
    int burstCount = 0;
    bool bursting = false;



    [SerializeField] InputActionReference shoot;

    private void Awake()
    {
        gyro = GetComponent<ControllerGyro>();

        foreach (var s in weaponSoundEffects)
            s.gamepadSpeakerOutputType = GamepadSpeakerOutputType.Speaker;

        foreach (var v in weaponVibrations)
            v.gamepadSpeakerOutputType = GamepadSpeakerOutputType.Vibration;

        currentVibrationSource = weaponVibrations[0];
        currentAudioSource = weaponSoundEffects[0];

        currentVibrationSource = weaponVibrations[0];
        currentAudioSource = weaponSoundEffects[0];
       
    }

    private void Start()
    {
        SetTriggerEffectWeapon(3);
        currentAudioSource.gamepadSpeakerOutputType = GamepadSpeakerOutputType.Speaker;
        currentVibrationSource.gamepadSpeakerOutputType = GamepadSpeakerOutputType.Vibration;
    }
    // Update is called once per frame
    void Update()
    {

        OnShootPressed(shoot.action.ReadValue<float>());

    }

    private void Fire()
    {
        currentAudioSource.PlayOnGamepad(0);
        currentVibrationSource.PlayOnGamepad(0);
        lastFireTime = Time.time;

        if (gyro == null) return;

        if (gyro.TryGetAimRay(out Ray ray))
        {

            if (Physics.Raycast(ray, out RaycastHit hit, 1000f, targetLayer))
            {
                if (hit.collider.TryGetComponent<MeshRenderer>(out var mr))
                    mr.material.color = Random.ColorHSV();
            }
        }
    }

    public void OnShootPressed(float value)
    {
        switch (currentWeaponType)
        {
            case WeaponType.PISTOL:
                if (value >= 0.5f && !triggerHeld) { triggerHeld = true; Fire(); }
                else if (value < 0.5f) triggerHeld = false;
                break;

            case WeaponType.RIFLE:
                if (value >= 0.9f && !triggerHeld) { triggerHeld = true; Fire(); }
                else if (value < 0.9f) triggerHeld = false;
                break;

            case WeaponType.SMG:
                if (value > 0.05f && Time.time - lastFireTime >= 0.1f) Fire();
                break;

            case WeaponType.BURST:
   
                if (!bursting && !triggerHeld && value >= 0.3f)
                {
                    triggerHeld = true;
                    bursting = true;
                    burstCount = 0;
                }


                if (bursting && Time.time - lastFireTime >= 0.143f)
                {
                    Fire();
                    burstCount++;
                    if (burstCount >= 4)
                    {
                        bursting = false;
                        SetTriggerEffectWeapon(8, 2, 8); 
                    }
                }


                if (!bursting && triggerHeld && value < 0.1f)
                {
                    triggerHeld = false;
                    SetTriggerEffectVibration(0, 8, 7);
                }
                break;

            case WeaponType.SHOTGUN:
                if (value >= 0.75f && !triggerHeld) { triggerHeld = true; Fire(); }
                else if (value < 0.75f) triggerHeld = false;
                break;
        }
    }

    private void SetTriggerEffectWeapon(int strength = 0, int startPos = 2, int endPos = 8) 
    {

        if (Gamepad.instance.GetPad() != null)
        {
            strength = Mathf.Clamp(strength, 0, 8);
            startPos = Mathf.Clamp(startPos, 2, 7);
            endPos = Mathf.Clamp(endPos, startPos, 8);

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
            var effect = new TriggerEffectParam(TriggerEffectMask.R2);
            effect.right.mode = TriggerEffectMode.Feedback;
            effect.right.feedback.position = (byte)position;
            effect.right.feedback.strength = (byte)strength;

            Gamepad.instance.GetPad().SetTriggerEffect(effect);
        }
    }

    private void SetTriggerEffectVibration(int position = 0, int amplitude = 3, int frequency = 10)
    {
        if (Gamepad.instance.GetPad() != null)
        {

            var effect = new TriggerEffectParam(TriggerEffectMask.R2);
            effect.right.mode = TriggerEffectMode.Vibration;
            effect.right.vibration.position = (byte)position;
            effect.right.vibration.amplitude = (byte)amplitude;
            effect.right.vibration.frequency = (byte)frequency;


            Gamepad.instance.GetPad().SetTriggerEffect(effect);
        }
    }

    public void OnChangeWeapon(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        isBurstFull = false;
        int step = Mathf.RoundToInt(context.ReadValue<Vector2>().x);
        if (step == 0) return;

        currentWeaponSlot = ((currentWeaponSlot + step) % 5 + 5) % 5;
        currentWeaponType = (WeaponType)currentWeaponSlot;
        icon.sprite = weaponIcons[currentWeaponSlot];
        currentVibrationSource = weaponVibrations[currentWeaponSlot];
        currentAudioSource = weaponSoundEffects[currentWeaponSlot];

        bursting = false;
        burstCount = 0;
        triggerHeld = false;

        switch (currentWeaponType)
        {
            case (WeaponType.PISTOL):
                SetTriggerEffectWeapon(3, 2, 4);
                break;

            case (WeaponType.SMG):
                SetTriggerEffectVibration(0, 8, 10);
                break;

            case (WeaponType.RIFLE):
                SetTriggerEffectWeapon(7, 4, 8);
                break;

            case (WeaponType.BURST):
                SetTriggerEffectVibration(0, 8, 7);

                break;
            case (WeaponType.SHOTGUN):
                SetTriggerEffectSloped(1, 8, 2, 6);
                break;

        }
    }

    private IEnumerator Respawn(GameObject gameObject)
    {
        yield return new WaitForSeconds(2f);

        gameObject.SetActive(true);


    }




}

