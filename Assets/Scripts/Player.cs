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
        Debug.Log(movement);
        Vector3 newPosition = transform.position + (Vector3)movement * moveSpeed;
        rb.MovePosition(newPosition);
    }
}
