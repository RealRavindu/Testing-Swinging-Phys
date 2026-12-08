using System;
using UnityEngine;

public class Magnet : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] Transform targetTransform, attractedTransform;
    [SerializeField] float maxDistToTarget = 1, magnetizeStrength = 4;
    [SerializeField] AnimationCurve magnetStrengthMod;

    private void Start()
    {
        rb = attractedTransform.GetComponent<Rigidbody>();
    }
    private void Update()
    {
        Vector3 displacementTowardsTarget = targetTransform.position - transform.position;
        Attract(displacementTowardsTarget);
    }

    void Attract(Vector3 displacement)
    {
        rb.AddForceAtPosition(displacement.normalized * magnetizeStrength * magnetStrengthMod.Evaluate(displacement.magnitude/maxDistToTarget), transform.position);
    }
}
