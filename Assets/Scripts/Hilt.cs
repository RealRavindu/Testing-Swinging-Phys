using UnityEngine;

public class Hilt : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] Transform targetTransform, swordTransform;
    [SerializeField] float maxDistToPlayer = 1, repositionStrength = 4;

    private void Start()
    {
        rb = swordTransform.GetComponent<Rigidbody>();
    }
    private void Update()
    {
        Vector3 displacementTowardsPlayer = targetTransform.position - transform.position;
        if (displacementTowardsPlayer.magnitude > maxDistToPlayer)
        {
            RepositionHilt(displacementTowardsPlayer);
        }
    }

    void RepositionHilt(Vector3 displacement)
    {
        rb.AddForceAtPosition(displacement.normalized * repositionStrength, transform.position);
    }
}
