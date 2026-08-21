using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLook : MonoBehaviour
{
    [SerializeField]
    private Transform playerBody;

    [SerializeField]
    private float sensitivity = 0.15f;

    //[SerializeField]
    //private InputManager inputManager;
    
    private float xRotation;
    private InputSystem_Actions input;

    void Awake()
    {
        input = InputManager.Instance.Actions;
    }

    void OnEnable()
    {
        input.Enable();
    }

    void OnDisable()
    {
        input.Disable();
    }

    void Update()
    {
        Vector2 look = input.Player.Look.ReadValue<Vector2>();

        float mouseX = look.x * sensitivity;
        float mouseY = look.y * sensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);

        transform.localRotation = Quaternion.Euler(xRotation, 0, 0);

        playerBody.Rotate(Vector3.up * mouseX);
    }
}