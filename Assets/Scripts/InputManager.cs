using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private PlayerInput playerInput;
    private InputAction moveInput;
    private InputAction rectifyInput;

    private InputAction scrollInput;


    public static Vector2 Movement;
    public static float MouseScrollInput;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        moveInput = playerInput.actions["Move"];
        scrollInput = playerInput.actions["Scroll"];
    }

    // Update is called once per frame
    void Update()
    {
        Movement = moveInput.ReadValue<Vector2>();
        MouseScrollInput = scrollInput.ReadValue<float>();
        Debug.Log($"[InputManager.Update] mouse scroll input: {MouseScrollInput}");
    }
}
