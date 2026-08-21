using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    public Camera playerCamera;
    public float interactDistance = 3f;

    //[SerializeField] private InputManager inputManager;

    private InputSystem_Actions input;

    private void Awake()
    {
        input = InputManager.Instance.Actions;

        input.Player.Interact.performed += ctx => TryInteract();
    }

    private void OnEnable()
    {
        input.Enable();
    }

    private void OnDisable()
    {
        input.Disable();
    }

    void TryInteract()
    {
        Debug.Log("Interact");
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f));

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            Interactable interactable =
                hit.collider.GetComponentInParent<Interactable>();

            if (interactable != null)
                interactable.Interact();
        }
    }
}