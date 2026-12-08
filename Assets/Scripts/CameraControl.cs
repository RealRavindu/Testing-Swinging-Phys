using UnityEngine;
using UnityEngine.InputSystem;

public class CameraControl : MonoBehaviour
{
    public bool clampingEnabled = false;
    [SerializeField] float sensitivity = 15f, clampValue;
    [SerializeField] AnimationCurve clampCurve;
    private Vector2 mouseDelta;
    private float mouseDeltaX, mouseDeltaY;
    [SerializeField] Transform playerTransform;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }
    private void Update()
    {
        float moddedSensitivity;
        moddedSensitivity = clampingEnabled ? clampCurve.Evaluate(Mathf.Abs(mouseDeltaY) / clampValue) * sensitivity : sensitivity;
        mouseDeltaX += Mouse.current.delta.ReadValue().x * sensitivity * Time.deltaTime;
        mouseDeltaY += Mouse.current.delta.ReadValue().y * moddedSensitivity * Time.deltaTime;
        if(clampingEnabled) mouseDeltaY = Mathf.Clamp(mouseDeltaY, -clampValue, clampValue);
        mouseDelta = new Vector2(mouseDeltaX, mouseDeltaY);

        transform.parent.localEulerAngles = new Vector3(mouseDelta.y * -1, 0, 0);
        playerTransform.localEulerAngles = new Vector3(0, mouseDelta.x, 0);
    }

}
