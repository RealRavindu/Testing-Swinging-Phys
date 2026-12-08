using UnityEngine;

public class Sword : MonoBehaviour
{
    Rigidbody rb;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Player")) return;
        collision.transform.GetComponent<IDamageable>()?.Damage(rb.linearVelocity.magnitude);
    }
}
