using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(Animator))]
public class PlayerVisual : MonoBehaviour
{
    private Controller _controller;
    private Player _player;
    private PlayerStateMachine _playerStateMachine;
    private SpriteRenderer _spriteRenderer;
    private Animator _animator;
    
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int GroundedHash = Animator.StringToHash("Grounded");
    private static readonly int VerticalVelocityHash = Animator.StringToHash("VerticalVelocity");
    private static readonly int CrouchHash = Animator.StringToHash("Crouching");
    
    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _playerStateMachine = GetComponentInParent<PlayerStateMachine>();
        _player = GetComponentInParent<Player>();
        _controller = GetComponentInParent<Controller>();
    }

    private void OnEnable()
    {
        _controller.OnFaceDirectionChanged += Flip;
    }

    private void Update()
    {
        UpdateAnimation();
    }

    private void UpdateAnimation()
    {
        _animator.SetFloat(SpeedHash, Mathf.Abs(_playerStateMachine.Velocity.x));
        _animator.SetFloat(VerticalVelocityHash, _playerStateMachine.Velocity.y);
        _animator.SetBool(GroundedHash, _playerStateMachine.IsGrounded);
        _animator.SetBool(CrouchHash, _playerStateMachine.IsCrouching);
    }

    private void Flip(float direction)
    {
        _spriteRenderer.flipX = direction < 0;
    }

    private void OnDisable()
    {
        _controller.OnFaceDirectionChanged -= Flip;
    }
}
