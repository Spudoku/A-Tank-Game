using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private PlayerInput playerInput;
    private InputAction moveInput;
    private InputAction rectifyInput;

    private InputAction scrollInput;


    public static Vector2 Movement;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        moveInput = playerInput.actions["Move"];
    }

    // Update is called once per frame
    void Update()
    {
        Movement = moveInput.ReadValue<Vector2>();
    }
}
