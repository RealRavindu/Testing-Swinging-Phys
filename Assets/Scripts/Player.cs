using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : Entity, IDamageable
{
    [SerializeField] InputAction moveAction;
    [SerializeField] float moveSpeed, maxSpeed, gravityScale, jumpStrength;
    Rigidbody rb;
    CharacterController controller;
    Vector3 finalVelocity;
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
        finalVelocity = Vector3.zero;
        CalculateAndAddGravity();
        CalculateAndAddKeyboardMovement();
        if (Keyboard.current.spaceKey.wasPressedThisFrame) Jump();
        controller.Move(finalVelocity);
    }
    void CalculateAndAddGravity()
    {
        finalVelocity = Vector3.down * gravityScale * Time.deltaTime;
    }
    void CalculateAndAddKeyboardMovement()
    {
        Vector3 movementDir = new Vector3(moveAction.ReadValue<Vector2>().x, 0, moveAction.ReadValue<Vector2>().y).normalized;
        movementDir = transform.TransformDirection(movementDir);
        //movement adding
        finalVelocity += movementDir * moveSpeed * Time.deltaTime;
    }
    void Jump()
    {
        finalVelocity += Vector3.up * jumpStrength;
    }
}
