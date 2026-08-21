using UnityEngine;

public class WeaponSway : MonoBehaviour
{
    public float swayAmount = 0.03f;
    public float maxSway = 0.08f;
    public float smooth = 8f;

    private Vector3 initialPosition;
    private InputSystem_Actions input;

    private void Awake()
    {
        input = InputManager.Instance.Actions;
    }

    private void OnEnable()
    {
        input.Enable();
    }

    private void OnDisable()
    {
        input.Disable();
    }

    private void Start()
    {
        initialPosition = transform.localPosition;
    }

    private void Update()
    {
        Vector2 look = input.Player.Look.ReadValue<Vector2>();

        float moveX = Mathf.Clamp(-look.x * swayAmount, -maxSway, maxSway);
        float moveY = Mathf.Clamp(-look.y * swayAmount, -maxSway, maxSway);

        Vector3 target = initialPosition + new Vector3(moveX, moveY, 0);

        transform.localPosition =
            Vector3.Lerp(transform.localPosition, target, smooth * Time.deltaTime);
    }
}