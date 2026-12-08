using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class SwordController : MonoBehaviour
{
    [SerializeField] Rigidbody swordRigidbody;
    [SerializeField] Transform crosshairMagnet, crosshair, playerMagnet, player;
    [Header("Sword Lift Variables")]
    [SerializeField] float swordMaxLiftDistance = 3;
    private bool isLiftingSword = false;
    [SerializeField] float swordLiftRate = 1.5f, liftDecayRate = 0.3f;
    [Header("Sword Thrust Variables")]
    [SerializeField] float swordMaxThrustDistance = 3;
    private bool isThrustingSword = false;
    [SerializeField] float swordThrustRate = 1.5f, thrustDecayRate = 0.3f;
    [Header("Sword Throw Variables")]
    [SerializeField] float swordThrowStrength = 500f;
    private bool isSwordThrown = false;
    [SerializeField] float swordThrowCooldown = 4;
    private float liftValue, thrustValue;
    private void Update()
    {
        if (Mouse.current.rightButton.isPressed)
        {
            isLiftingSword = true;
            liftValue += swordLiftRate * Time.deltaTime;
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                if (!isSwordThrown) ThrowSword();
            }
        }
        else if (Mouse.current.leftButton.isPressed)
        {
            isThrustingSword=true;
            thrustValue += swordThrustRate * Time.deltaTime;
        }
        //decay
        if(!isLiftingSword) liftValue -= liftDecayRate * Time.deltaTime;
        if(!isThrustingSword) thrustValue -= liftDecayRate * Time.deltaTime;
        isLiftingSword = false; isThrustingSword = false;
        //clamp
        liftValue = Mathf.Clamp(liftValue, 0, swordMaxLiftDistance);
        thrustValue = Mathf.Clamp(thrustValue, 0, swordMaxThrustDistance);

        playerMagnet.position = Vector3.Lerp(player.position, player.position + Vector3.up * swordMaxLiftDistance, liftValue / swordMaxLiftDistance);
        crosshairMagnet.position = Vector3.Lerp(crosshair.position, crosshair.position + crosshair.forward * swordMaxThrustDistance, thrustValue / swordMaxThrustDistance);
    }
    void ThrowSword()
    {
        swordRigidbody.AddForce(crosshair.forward * swordThrowStrength * (liftValue / swordMaxLiftDistance));
        StartCoroutine(swordThrowCooldownRoutine());
    }
    IEnumerator swordThrowCooldownRoutine()
    {
        isSwordThrown = true;
        yield return new WaitForSeconds(swordThrowCooldown);
        isSwordThrown = false;
    }
}
