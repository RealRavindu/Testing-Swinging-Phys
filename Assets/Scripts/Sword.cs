using UnityEngine;

public class Sword : MonoBehaviour
{
    [SerializeField] Rigidbody rb;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Player")) return;
        collision.transform.GetComponent<IDamageable>()?.Damage(rb.linearVelocity.magnitude);
    }
}
