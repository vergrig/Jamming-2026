using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

[RequireComponent(typeof(CharacterController))]
public class FPSController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraTransform;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5.5f;
    [SerializeField] private float jumpHeight = 1.2f;
    [SerializeField] private float gravity = -20f; // stronger than -9.81 feels better in games

    [Header("Look")]
    [SerializeField] private float mouseSensitivity = 0.04f; // tuned for <Mouse>/delta
    [SerializeField] private float gamepadLookSensitivity = 120f; // deg/sec
    [SerializeField] private float pitchMin = -85f;
    [SerializeField] private float pitchMax = 85f;

    private CharacterController controller;

    private Vector2 moveInput;
    private Vector2 lookInput;
    private bool jumpPressed;

    private float pitch;
    private float verticalVelocity;

    [Header("Interaction")]
    [SerializeField] private float interactRange = 2.5f;
    [SerializeField] private LayerMask interactMask = ~0; // everything by default
    [SerializeField] private TextMeshProUGUI interactPromptText;
    [SerializeField] private GameObject interactPromptRoot; // the prompt object to show/hide

    private Interactable currentInteractable;
    private bool interactPressed;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (cameraTransform == null)
        {
            var cam = GetComponentInChildren<Camera>();
            if (cam != null) cameraTransform = cam.transform;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (interactPromptRoot != null) 
        {
            interactPromptRoot.SetActive(false);
        }
    }

    private void Update()
    {
        HandleLook();
        HandleMove();
        HandleCursorToggle();
        HandleInteraction();
    }

    private void HandleLook()
    {
        // Mouse delta is already "per frame-ish"; gamepad usually needs dt scaling
        bool usingGamepad = Gamepad.current != null && Gamepad.current.wasUpdatedThisFrame;

        float yawDelta;
        float pitchDelta;

        if (usingGamepad)
        {
            yawDelta = lookInput.x * gamepadLookSensitivity * Time.deltaTime;
            pitchDelta = lookInput.y * gamepadLookSensitivity * Time.deltaTime;
        }
        else
        {
            yawDelta = lookInput.x * mouseSensitivity;
            pitchDelta = lookInput.y * mouseSensitivity;
        }

        // Yaw: rotate body left/right
        transform.Rotate(Vector3.up * yawDelta);

        // Pitch: rotate camera up/down
        pitch -= pitchDelta;
        pitch = Mathf.Clamp(pitch, pitchMin, pitchMax);
        if (cameraTransform != null)
            cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void HandleMove()
    {
        bool grounded = controller.isGrounded;

        // Keep a small downward force so we "stick" to ground
        if (grounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        // Jump
        if (grounded && jumpPressed)
        {
            // v = sqrt(2 * jumpHeight * -gravity)
            verticalVelocity = Mathf.Sqrt(2f * jumpHeight * -gravity);
            jumpPressed = false;
        }

        // Gravity
        verticalVelocity += gravity * Time.deltaTime;

        // Horizontal movement in local space
        Vector3 move = (transform.right * moveInput.x + transform.forward * moveInput.y) * moveSpeed;

        // Final velocity
        Vector3 velocity = move + Vector3.up * verticalVelocity;

        controller.Move(velocity * Time.deltaTime);

        // If jump was pressed in air, consume it (simple version)
        jumpPressed = false;
    }

    private void HandleInteraction()
    {
        currentInteractable = null;

        // Camera is the “eyes”
        if (cameraTransform == null)
            return;

        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactRange, interactMask, QueryTriggerInteraction.Ignore))
        {
            // Look for Interactable on the hit object or its parents
            currentInteractable = hit.collider.GetComponentInParent<Interactable>();
        }

        // UI prompt
        bool shouldShow = currentInteractable != null;

        if (interactPromptRoot != null)
            interactPromptRoot.SetActive(shouldShow);

        if (shouldShow && interactPromptText != null)
            interactPromptText.text = $"{currentInteractable.prompt} [E]";

        // Interact
        if (shouldShow && interactPressed)
        {
            currentInteractable.Interact();
        }

        interactPressed = false;
    }

    private void HandleCursorToggle()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            bool locked = Cursor.lockState == CursorLockMode.Locked;
            Cursor.lockState = locked ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = !locked;
        }
    }

    // PlayerInput (Send Messages) will call these:

    private void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void OnLook(InputValue value)
    {
        lookInput = value.Get<Vector2>();
    }

    private void OnJump(InputValue value)
    {
        if (value.isPressed) jumpPressed = true;
    }

    private void OnInteract(UnityEngine.InputSystem.InputValue value)
    {
        if (value.isPressed) interactPressed = true;
    }
}
