using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Controller : MonoBehaviour
{
    private PlayerInput _playerInput;
    
    public float MoveInput { get; private set; }

    public event Action OnJumpPressed;
    public event Action OnJumpRelease;
    public event Action<float> OnFaceDirectionChanged;
    public event Action<bool> OnCrouchChanged;

    private bool _crouchHeld;
    private int _facing = 1;

    private void Awake()
    {
        _playerInput = new PlayerInput();
    }

    private void OnEnable()
    {
        _playerInput.Player.Enable();

        _playerInput.Player.Jump.performed += OnJump;
        _playerInput.Player.Jump.canceled += OnJumpCancel;
        _playerInput.Player.Crouch.performed += OnCrouchStart;
        _playerInput.Player.Crouch.canceled += OnCrouchEnd;
    }

    private void Update()
    {
        MoveInput = _playerInput.Player.Move.ReadValue<float>();

        int dir = MoveInput > 0.01f ? 1 : MoveInput < -0.01f ? -1 : 0;
        if (dir != 0 && dir != _facing)
        {
            _facing = dir;
            OnFaceDirectionChanged?.Invoke(_facing);
        }
    }

    private void OnJump(InputAction.CallbackContext ctx) => OnJumpPressed?.Invoke();
    private void OnJumpCancel(InputAction.CallbackContext ctx) => OnJumpRelease?.Invoke();
    private void OnCrouchStart(InputAction.CallbackContext ctx) => OnCrouchChanged?.Invoke(true);
    private void  OnCrouchEnd(InputAction.CallbackContext ctx)  => OnCrouchChanged?.Invoke(false);

    private void OnDisable()
    {
        _playerInput.Player.Jump.performed -= OnJump;
        _playerInput.Player.Jump.canceled -= OnJumpCancel;
        _playerInput.Player.Crouch.performed -= OnCrouchStart;
        _playerInput.Player.Crouch.canceled -= OnCrouchEnd;

        _playerInput.Player.Enable();
    }
}
