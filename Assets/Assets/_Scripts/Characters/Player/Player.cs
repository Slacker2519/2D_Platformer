using System;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(Controller), typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    private Rigidbody2D _rigidbody2D;
    private Controller _controller;

    [FormerlySerializedAs("_speed")]
    [Header("Movement")]
    [SerializeField] private float _runSpeed = 5f;
    [SerializeField] private float _jumpForce = 13f;
    
    [Header("Ground Check")]
    [SerializeField] private float _groundCheckSize = .5f;
    [SerializeField] private float _groundCheckDistance = 0.05f;
    [SerializeField] private LayerMask _groundLayer;
    private const float GroundCheckHeight = .1f;
    private bool _isGrounded;

    [Header("Crouch")] 
    [SerializeField] private float _ceilingCastWidth;
    [SerializeField] private float _ceilingCastHeight;
    [SerializeField] private float _ceilingCastOffset;
    [SerializeField] private float _rollingSpeed = 6f;
    private bool _crouchPressed;

    private float _applySpeed;
    
    public bool IsCrouching { get; private set; }
    private Vector2 _groundBoxSize => new Vector2(_groundCheckSize, GroundCheckHeight);
    private Vector2 _ceilingBoxSize => new Vector2(_ceilingCastWidth, _ceilingCastHeight);
    public bool IsGrounded => _isGrounded;
    public Vector2 Velocity => _rigidbody2D.linearVelocity;

    private void Awake()
    {
        Application.targetFrameRate = 120;
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _controller = GetComponent<Controller>();
    }

    private void OnEnable()
    {
        _controller.OnJumpPressed += OnJump;
        _controller.OnCrouchChanged += OnPressingCrouch;
    }
    
    private void Start() => _applySpeed = _runSpeed;

    private void FixedUpdate()
    {
        CheckGrounded();
        UpdateCrouch();
        Move(_controller.MoveInput);
    }

    private void Move(float input)
    {
        _rigidbody2D.linearVelocity = new Vector2(input * _applySpeed, _rigidbody2D.linearVelocityY);
    }

    private void OnJump()
    {
        if (!_isGrounded) return;
        _rigidbody2D.linearVelocity = new Vector2(_rigidbody2D.linearVelocityX, _jumpForce);
    }

    private void CheckGrounded()
    {
        RaycastHit2D hit = Physics2D.BoxCast(
            transform.position, 
            _groundBoxSize, 
            0f, 
            Vector2.down, 
            _groundCheckDistance, 
            _groundLayer
        );
        
        _isGrounded = hit.collider != null;
    }

    private void OnPressingCrouch(bool crouch)
    {
        _crouchPressed = crouch;
    }

    private bool CanStand()
    {
        RaycastHit2D hit = Physics2D.BoxCast(
            transform.position,
            _ceilingBoxSize,
            0f,
            Vector2.up,
            _ceilingCastOffset,
            _groundLayer
        );
        
        return hit.collider == null;
    }

    private void UpdateCrouch()
    {
        if (!_isGrounded) return;

        if (_crouchPressed || !CanStand())
            IsCrouching = true;
        else
            IsCrouching = false;

        _applySpeed = IsCrouching ? _rollingSpeed : _runSpeed;
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        // groundcheck cast
        Gizmos.DrawWireCube(
            transform.position + Vector3.down * _groundCheckDistance,
            _groundBoxSize
        );
        
        // ceilingcheck cast
        Gizmos.DrawWireCube(
            transform.position + Vector3.up * _ceilingCastOffset,
            _ceilingBoxSize
        );
    }

    private void OnDisable()
    {
        _controller.OnJumpPressed -= OnJump;
        _controller.OnCrouchChanged -= OnPressingCrouch;
    }
}
