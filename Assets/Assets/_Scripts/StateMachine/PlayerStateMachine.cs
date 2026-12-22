using System;
using UnityEngine;
using UnityEngine.Serialization;

public class PlayerStateMachine : MonoBehaviour
{
    #region Variables
    private Rigidbody2D _rigidbody2D;
    private Controller _controller;
    private PlayerBaseState _currentState;
    private PlayerStateFactory _states;

    [Header("Movement")]
    [SerializeField] private float _runSpeed = 5f;
    [SerializeField] private float _jumpForce = 13f;
    [SerializeField] private float _jumpBufferTime = .1f;
    [SerializeField] private float _gravityScale = 4f;
    private float _applySpeed;
    private float _jumpBufferTimer;
    
    [Header("Ground Check")]
    [SerializeField] private float _groundCheckSize = .5f;
    [SerializeField] private float _groundCheckDistance = .05f;
    [SerializeField] private LayerMask _groundLayer;
    private const float GroundCheckHeight = .1f;
    private bool _isGrounded;
    
    [Header("Crouch")] 
    [SerializeField] private float _ceilingCastWidth;
    [SerializeField] private float _ceilingCastHeight;
    [SerializeField] private float _ceilingCastOffset;
    [SerializeField] private float _rollSpeed = 6f;
    private bool _noCeiling;
    private bool _crouchPressed;
    private bool _isCrouching;

    [Header("Air Jump")]
    [SerializeField] private int _airJumpNumber = 1;
    private int _currentAirJumpNumber;
    
    [Header("Dash")]
    [SerializeField] private float _dashSpeed = 20f;
    [SerializeField] private float _dashDuration = .5f;
    [SerializeField] private float _dashCooldown = .5f;
    [SerializeField] private int _dashNumber = 1;
    private int _currentDashNumber;
    private float _dashReadyTime;
    private bool _isDashPressed;

    [Header("Wall Grab")] 
    [SerializeField] private float _wallCheckOffset = 0.6f;
    [SerializeField] private float _wallCheckWidth;
    [SerializeField] private float _wallCheckHeight;
    [SerializeField] private float _yOffset;
    private bool _isWallTouched;

    [Header("Wall Jump")] [SerializeField, Range(0, 80)] 
    private int _wallJumpAngle = 45;
    [SerializeField] private float _wallJumpSpeed = 12f;
    [SerializeField] private float _wallJumpLockTime = .15f;
    [SerializeField] private float _airAcceleration = 50f;
    #endregion
    
    #region Getters & Setters
    public bool IsCrouching => _isCrouching;
    private Vector2 _groundBoxSize => new Vector2(_groundCheckSize, GroundCheckHeight);
    private Vector2 _ceilingBoxSize => new Vector2(_ceilingCastWidth, _ceilingCastHeight);
    private Vector2 _wallBoxSize => new Vector2(_wallCheckWidth, _wallCheckHeight);
    public Controller Controller => _controller;
    public Rigidbody2D Rigidbody2D => _rigidbody2D;
    public PlayerBaseState CurrentState { get => _currentState; set => _currentState = value; }
    public bool IsGrounded => _isGrounded;
    public bool CanJump => _jumpBufferTimer > 0f;
    public float JumpForce => _jumpForce;
    public float RunSpeed => _runSpeed;
    public float RollSpeed => _rollSpeed;
    public int CurrentAirJumpNumber
    {
        get => _currentAirJumpNumber;
        set => _currentAirJumpNumber = value;
    }
    public bool CanAirJump => _currentAirJumpNumber > 0 && _jumpBufferTimer > 0f;
    public float DashSpeed => _dashSpeed;
    public float DashDuration => _dashDuration;
    public float GravityScale => _gravityScale;
    public int CurrentDashNumber
    {
        get => _currentDashNumber;
        set => _currentDashNumber = value;
    }
    public int WhenDashCooldown { get; set; }
    public bool CanDash => Time.time >= _dashReadyTime && _isDashPressed && _currentDashNumber > 0;
    public bool IsWallTouched => _isWallTouched;
    public int WallJumpAngle => _wallJumpAngle;
    public float  WallJumpSpeed => _wallJumpSpeed;
    public float WallJumpLockTime => _wallJumpLockTime;
    public float AirAcceleration => _airAcceleration;
    public int WallDir { get; set; }
    public bool CanWallJump => _isWallTouched && _jumpBufferTimer > 0f;
    #endregion
    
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
        _controller.OnJumpPressed += OnPressingJump;
        _controller.OnCrouchChanged += OnPressingCrouch;
        _controller.OnDashPressed += OnPressingDash;
        _controller.OnDashReleased += OnDashRelease;
    }

    private void Start()
    {
        _rigidbody2D.gravityScale = _gravityScale; 
        _currentState = _states.Grounded();
        _currentState.EnterState();
    }

    private void FixedUpdate()
    {
        JumpBufferTimer();
        
        CheckGrounded();
        CheckCeiling();
        CheckWall();
        CanCrouch();
        _currentState.UpdateStates();
    }

    private void JumpBufferTimer()
    {
        if (_jumpBufferTimer < 0) _jumpBufferTimer = 0f;
        _jumpBufferTimer -= Time.fixedDeltaTime;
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

    private void CheckWall()
    {
        Vector2 dir = _controller.Facing > 0 ? Vector2.right :  Vector2.left;
        
        _isWallTouched = Physics2D.BoxCast(
            new Vector3(transform.position.x, transform.position.y + _yOffset, transform.position.z), 
            _wallBoxSize, 
            0f, 
            dir, 
            _wallCheckOffset, 
            _groundLayer
        );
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
    
    private void OnPressingCrouch(bool crouch) => _crouchPressed = crouch;

    private void OnPressingJump() => _jumpBufferTimer = _jumpBufferTime;
    
    private void OnPressingDash() => _isDashPressed = true;
    
    private void OnDashRelease() => _isDashPressed = false;
    
    public void ConsumeJump() => _jumpBufferTimer = 0f;
    
    public void ResetAirJump() => _currentAirJumpNumber = _airJumpNumber;

    public void StartDashCooldown()
    {
        if (WhenDashCooldown == _dashNumber)
        {
            _dashReadyTime = Time.time + _dashCooldown;
            WhenDashCooldown = 0;
        }
        
    }
    
    public void ResetDash() => _currentDashNumber = _dashNumber;
    
    public void SetAnimation(PlayerStates state) => OnAnimationChanged?.Invoke(state);

    public void SetVelocityX(float x) => _rigidbody2D.linearVelocityX = x;
    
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

        // wallcheck cast
        int facing = _controller != null ? _controller.Facing : 1;

        Vector3 origin = new Vector3(transform.position.x, transform.position.y + _yOffset, transform.position.z);
        Vector3 end = facing > 0 
            ? origin + Vector3.right * _wallCheckOffset 
            : origin + Vector3.left * _wallCheckOffset;

        Gizmos.DrawWireCube(end, _wallBoxSize);
    }
    
    private void OnDisable()
    {
        _controller.OnJumpPressed -= OnPressingJump;
        _controller.OnCrouchChanged -= OnPressingCrouch;
        _controller.OnDashPressed -= OnPressingDash;
        _controller.OnDashReleased -= OnDashRelease;
    }
}
