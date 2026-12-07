using UnityEngine;
using UnityEngine.InputSystem;

public class Player : Entity, IDamageable
{
    [SerializeField] InputAction moveAction;
    [SerializeField] float moveSpeed, maxSpeed, gravityScale;
    Rigidbody rb;
    CharacterController controller;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        controller = GetComponent<CharacterController>();
    }
    private void OnEnable()
    {
        moveAction.Enable();
    }
    private void OnDisable()
    {
        moveAction.Disable();
    }
    private void Update()
    {
        Vector3 finalVelocity;
        finalVelocity = Vector3.down * gravityScale * Time.deltaTime;
        Vector3 movementDir = new Vector3(moveAction.ReadValue<Vector2>().x, 0, moveAction.ReadValue<Vector2>().y).normalized;
        movementDir = transform.TransformDirection(movementDir);
        finalVelocity += movementDir * moveSpeed * Time.deltaTime;
        controller.Move(finalVelocity);
    }
}
