using System;
using UnityEngine;
using UnityEngine.Serialization;

public class PlayerStateMachine : MonoBehaviour
{
    private Rigidbody2D _rigidbody2D;
    private Controller _controller;

    [Header("Movement")]
    [SerializeField] private float _runSpeed = 5f;
    [SerializeField] private float _jumpForce = 13f;
    [SerializeField] private float _jumpBufferTime = .1f;
    
    [Header("Ground Check")]
    [SerializeField] private float _groundCheckSize = .5f;
    [SerializeField] private float _groundCheckDistance = .05f;
    [SerializeField] private LayerMask _groundLayer;
    private const float GroundCheckHeight = .1f;
    
    [Header("Crouch")] 
    [SerializeField] private float _ceilingCastWidth;
    [SerializeField] private float _ceilingCastHeight;
    [SerializeField] private float _ceilingCastOffset;
    [SerializeField] private float _rollSpeed = 6f;

    private PlayerBaseState _currentState;
    private PlayerStateFactory _states;
    private float _applySpeed;
    private float _jumpBufferTimer;
    private readonly int _jumpNumber = 2;
    private int _currentJumpNumber;
    private bool _isGrounded;
    private bool _noCeiling;
    private bool _crouchPressed;
    private bool _isCrouching;
    
    public bool IsCrouching => _isCrouching;
    private Vector2 _groundBoxSize => new Vector2(_groundCheckSize, GroundCheckHeight);
    private Vector2 _ceilingBoxSize => new Vector2(_ceilingCastWidth, _ceilingCastHeight);
    public Controller Controller => _controller;
    public Rigidbody2D Rigidbody2D => _rigidbody2D;
    public PlayerBaseState CurrentState { get => _currentState; set => _currentState = value; }
    public bool IsGrounded => _isGrounded;
    public bool JumpRequested { get; private set; }
    public float JumpForce => _jumpForce;
    public float RunSpeed => _runSpeed;
    public float RollSpeed => _rollSpeed;
    public int JumpNumber => _jumpNumber;
    public int CurrentJumpNumber
    {
        get => _currentJumpNumber;
        set => _currentJumpNumber = value;
    }

    public event Action<PlayerStates> OnAnimationChanged;

    private void Awake()
    {
        Application.targetFrameRate = 120;
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _controller = GetComponent<Controller>();
        _states = new PlayerStateFactory(this);
    }

    private void OnEnable()
    {
        _controller.OnJumpPressed += HandleJumpPressed;
        _controller.OnCrouchChanged += OnPressingCrouch;
    }

    private void Start()
    {
        _currentState = _states.Grounded();
        _currentState.EnterState();
        _currentJumpNumber = _jumpNumber;
    }

    private void FixedUpdate()
    {
        _jumpBufferTimer -= Time.fixedDeltaTime;
        
        CheckGrounded();
        CheckCeiling();
        CanCrouch();
        ProcessJumpCondition();
        _currentState.UpdateStates();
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
    
    private void CheckCeiling()
    {
        RaycastHit2D hit = Physics2D.BoxCast(
            transform.position,
            _ceilingBoxSize,
            0f,
            Vector2.up,
            _ceilingCastOffset,
            _groundLayer
        );
        
        _noCeiling = hit.collider == null;
    }

    private void CanCrouch()
    {
        if (!_isGrounded)
        {
            _isCrouching = false;
            return;
        }

        if (_crouchPressed || !_noCeiling)
            _isCrouching = true;
        else
            _isCrouching = false;
    }

    private void ProcessJumpCondition() => JumpRequested = _currentJumpNumber > 0 && _jumpBufferTimer > 0f;
    
    private void OnPressingCrouch(bool crouch) => _crouchPressed = crouch;

    private void HandleJumpPressed() => _jumpBufferTimer = _jumpBufferTime;
    
    public void ConsumeJump() => _jumpBufferTimer = 0f;
    
    public void SetAnimation(PlayerStates state) => OnAnimationChanged?.Invoke(state);
    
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
        _controller.OnJumpPressed -= HandleJumpPressed;
        _controller.OnCrouchChanged -= OnPressingCrouch;
    }
}
