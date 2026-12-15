using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Controller : MonoBehaviour
{
    public int MoveInput { get; private set; }

    public event Action OnJumpPressed;
    public event Action<int> OnFaceDirectionChanged;
    public event Action<bool> OnCrouchChanged;

    private bool _crouchHeld;

    private int _facing = 1;

    private void Update()
    {
        GetInput();
    }
    
    private void GetInput()
    {
        MoveInput = 0;
        if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed) 
            MoveInput = 1;
        else if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed) 
            MoveInput = -1;

        if (MoveInput != 0 && MoveInput != _facing)
        {
            _facing = MoveInput;
            OnFaceDirectionChanged?.Invoke(_facing);
        }
        
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
            OnJumpPressed?.Invoke();

        bool crouchHeld = Keyboard.current.ctrlKey.isPressed || Keyboard.current.cKey.isPressed;
        if (crouchHeld != _crouchHeld)
        {
            _crouchHeld = crouchHeld;
            OnCrouchChanged?.Invoke(_crouchHeld);
        }
    }
}
