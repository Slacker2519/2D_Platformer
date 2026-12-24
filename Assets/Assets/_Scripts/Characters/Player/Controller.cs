using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Controller : MonoBehaviour
{
    private PlayerInput _playerInput;
    
    public event Action OnJumpPressed;
    public event Action<float> OnFaceDirectionChanged;
    public event Action<bool> OnCrouchChanged;
    public event Action OnDashPressed;
    public event Action OnDashReleased;

    private int _facing = 1;

    public float MoveInput { get; private set; }
    public int Facing => _facing;
    public int MoveDirection => MoveInput > 0f ? 1 : MoveInput < 0f ? -1 : 0;
    public float LookInput { get; private set; }

    private void Awake()
    {
        _playerInput = new PlayerInput();
    }

    private void OnEnable()
    {
        _playerInput.Player.Enable();

        _playerInput.Player.Jump.performed += OnJump;
        _playerInput.Player.Crouch.performed += OnCrouchStart;
        _playerInput.Player.Crouch.canceled += OnCrouchEnd;
        _playerInput.Player.Dash.performed += OnDash;
        _playerInput.Player.Dash.canceled += OnDashRelease;
    }

    private void Update()
    {
        MoveInput = _playerInput.Player.Move.ReadValue<float>();
        LookInput = _playerInput.Player.LookUpDown.ReadValue<float>();

        int dir = MoveInput > 0.01f ? 1 : MoveInput < -0.01f ? -1 : 0;
        if (dir != 0 && dir != _facing)
        {
            _facing = dir;
            OnFaceDirectionChanged?.Invoke(_facing);
        }
    }
    
    public void SetFacing(int dir)
    {
        _facing = dir;
        OnFaceDirectionChanged?.Invoke(dir);
    }

    private void OnJump(InputAction.CallbackContext ctx) => OnJumpPressed?.Invoke();
    private void OnCrouchStart(InputAction.CallbackContext ctx) => OnCrouchChanged?.Invoke(true);
    private void  OnCrouchEnd(InputAction.CallbackContext ctx)  => OnCrouchChanged?.Invoke(false);
    private void OnDash(InputAction.CallbackContext ctx) => OnDashPressed?.Invoke();
    private void OnDashRelease(InputAction.CallbackContext ctx) => OnDashReleased?.Invoke();

    private void OnDisable()
    {
        _playerInput.Player.Jump.performed -= OnJump;
        _playerInput.Player.Crouch.performed -= OnCrouchStart;
        _playerInput.Player.Crouch.canceled -= OnCrouchEnd;
        _playerInput.Player.Dash.performed -= OnDash;
        _playerInput.Player.Dash.canceled -= OnDashRelease;

        _playerInput.Player.Disable();
    }
}
