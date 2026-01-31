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
    [SerializeField] private float gravity = -20f; 

    [Header("Look")]
    //[SerializeField] private float baseMouseSensitivity = 0.04f;
    [SerializeField] private float mouseSensitivity = 0.04f;  
    [SerializeField] private float gamepadLookSensitivity = 120f;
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
    [SerializeField] private LayerMask interactMask = ~0;
    [SerializeField] private TextMeshProUGUI interactPromptText;
    [SerializeField] private GameObject interactPromptRoot; 

    [Header("Menu Control")]
    [SerializeField] private PauseMenuUI pauseMenu;
    private bool inputEnabled = true;

    private bool forceLooking;
    private float forceLookTime;
    private float forceLookDuration;

    private Vector3 forceLookTarget;
    private Quaternion forceStartYaw;
    private Quaternion forceTargetYaw;

    private float forceStartPitch;
    private float forceTargetPitch;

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
        if (!inputEnabled) return;
        if (forceLooking)
            HandleForcedLook();
        else
            HandleLook();
            HandleMove();
        
        HandleInteraction();
        HandleCursorToggle();
        
    }

    private void HandleLook()
    {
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

        transform.Rotate(Vector3.up * yawDelta);

        pitch -= pitchDelta;
        pitch = Mathf.Clamp(pitch, pitchMin, pitchMax);
        if (cameraTransform != null)
            cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void HandleMove()
    {
        // not critical for now but could be useful later
        bool grounded = controller.isGrounded;

        // fight floating
        if (grounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        if (grounded && jumpPressed)
        {
            verticalVelocity = Mathf.Sqrt(2f * jumpHeight * -gravity);
            jumpPressed = false;
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 move = (transform.right * moveInput.x + transform.forward * moveInput.y) * moveSpeed;

        Vector3 velocity = move + Vector3.up * verticalVelocity;

        controller.Move(velocity * Time.deltaTime);

        jumpPressed = false;
    }

    private void HandleInteraction()
    {
         // todo: pick up and put down
        currentInteractable = null;

        // unnecessary check, it's always not null
        //if (cameraTransform == null)
        //    return;

        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactRange, interactMask, QueryTriggerInteraction.Ignore))
        {
            currentInteractable = hit.collider.GetComponentInParent<Interactable>();
        }

        bool shouldShow = currentInteractable != null;

        if (interactPromptRoot != null)
            interactPromptRoot.SetActive(shouldShow);

        if (shouldShow && interactPromptText != null)
            interactPromptText.text = $"{currentInteractable.prompt} [E]";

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

    private void OnInteract(InputValue value)
    {
        if (value.isPressed) 
        {
            // press or hold?
            interactPressed = true;
            Debug.Log("Interact pressed!");
        }
    }

    private void HandleForcedLook()
    {
        forceLookTime += Time.deltaTime;
        float t = Mathf.Clamp01(forceLookTime / forceLookDuration);

        float eased = t * t * (3f - 2f * t);

        transform.rotation = Quaternion.Slerp(forceStartYaw, forceTargetYaw, eased);

        pitch = Mathf.Lerp(forceStartPitch, forceTargetPitch, eased);
        cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        if (t >= 1f)
        {
            transform.rotation = forceTargetYaw;
            pitch = forceTargetPitch;
            cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

            forceLooking = false;
            lookInput = Vector2.zero;
        }
    }

    public void ForceLookAt(Vector3 worldPoint, float duration)
    {
        if (cameraTransform == null) return;

        forceLooking = true;
        forceLookTime = 0f;
        forceLookDuration = Mathf.Max(0.01f, duration);

        forceStartYaw = transform.rotation;
        forceStartPitch = pitch;

        Vector3 toTarget = (worldPoint - cameraTransform.position).normalized;
        Vector3 flatDir = new Vector3(toTarget.x, 0f, toTarget.z);

        if (flatDir.sqrMagnitude < 0.0001f)
            flatDir = transform.forward;

        forceTargetYaw = Quaternion.LookRotation(flatDir, Vector3.up);

        Vector3 localDir = transform.InverseTransformDirection(toTarget);
        float targetPitch =
            -Mathf.Atan2(localDir.y, new Vector2(localDir.x, localDir.z).magnitude) * Mathf.Rad2Deg;

        forceTargetPitch = Mathf.Clamp(targetPitch, pitchMin, pitchMax);

        // needed to clear looking
        lookInput = Vector2.zero;
    }

    public void SetInputEnabled(bool enabled)
    {
        inputEnabled = enabled;
        lookInput = Vector2.zero;
        moveInput = Vector2.zero;
    }

    public void SetMouseSensitivity(float value)
    {
        mouseSensitivity = value;// * baseMouseSensitivity;
    }

    private void OnCancel(InputValue value)
    {
        Debug.Log("Pause menu toggle input received.");
        if (value.isPressed)
            pauseMenu.TogglePause();
    }
}
