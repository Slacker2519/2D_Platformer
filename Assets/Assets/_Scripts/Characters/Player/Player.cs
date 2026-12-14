using System;
using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(Controller), typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    private Rigidbody2D _rigidbody2D;
    private Controller _controller;

    [Header("Movement")]
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _jumpForce = 13f;
    
    [FormerlySerializedAs("_groundCheckRange")]
    
    [Header("Ground Check")]
    [SerializeField] private float _groundCheckSize = .5f;
    [SerializeField] private float _groundCheckDistance = 0.05f;
    [SerializeField] private LayerMask _groundLayer;
    private const float GroundCheckHeight = .1f;
    private bool _isGrounded;
    
    private Vector2 GroundBoxSize => new Vector2(_groundCheckSize, GroundCheckHeight);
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
    }

    private void Start()
    {
        
    }

    private void FixedUpdate()
    {
        CheckGrounded();
        Move(_controller.MoveInput);
    }

    private void Move(int input)
    {
        _rigidbody2D.linearVelocity = new Vector2(input * _speed, _rigidbody2D.linearVelocityY);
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
            GroundBoxSize, 
            0f, 
            Vector2.down, 
            _groundCheckDistance, 
            _groundLayer);
        
        _isGrounded = hit.collider != null;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = _isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireCube(
            transform.position + Vector3.down * _groundCheckDistance,
            GroundBoxSize
            );
    }

    private void OnDisable()
    {
        _controller.OnJumpPressed -= OnJump;
    }
}
