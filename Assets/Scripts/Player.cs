using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] InputAction moveAction;
    [SerializeField] float moveSpeed;
    Rigidbody rb;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        Vector2 movement = moveAction.ReadValue<Vector2>();
        rb.AddForce(movement.normalized * moveSpeed * Time.deltaTime);
    }
}
