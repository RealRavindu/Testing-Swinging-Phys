using UnityEngine;

public class Magnet : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] Transform targetTransform, attractedTransform;
    [SerializeField] float maxDistToTarget = 1, repositionStrength = 4;

    private void Start()
    {
        rb = attractedTransform.GetComponent<Rigidbody>();
    }
    private void Update()
    {
        Vector3 displacementTowardsPlayer = targetTransform.position - transform.position;
        if (displacementTowardsPlayer.magnitude > maxDistToTarget)
        {
            Attract(displacementTowardsPlayer);
        }
    }

    void Attract(Vector3 displacement)
    {
        rb.AddForceAtPosition(displacement.normalized * repositionStrength, transform.position);
    }
}
