using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private PlayerInput playerInput;
    private InputAction moveInput;
    private InputAction rectifyInput;

    private InputAction scrollInput;

    private InputAction useInput;
    public static Vector2 Movement;
    public static float MouseScrollInput;

    public static bool useWasPressed;
    public static bool useWasHeld;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        moveInput = playerInput.actions["Move"];
        scrollInput = playerInput.actions["Scroll"];
        useInput = playerInput.actions["Attack"];
    }

    // Update is called once per frame
    void Update()
    {
        Movement = moveInput.ReadValue<Vector2>();
        MouseScrollInput = scrollInput.ReadValue<float>();
        // Debug.Log($"[InputManager.Update] mouse scroll input: {MouseScrollInput}");

        useWasPressed = useInput.WasPressedThisFrame();
        useWasHeld = useInput.IsPressed();
    }
}
