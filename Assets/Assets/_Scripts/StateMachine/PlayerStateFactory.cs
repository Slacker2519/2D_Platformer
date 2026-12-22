using System.Collections.Generic;

public enum PlayerStates
{
    None,
    Grounded,
    Jump,
    Idle,
    Run,
    Crouch,
    Roll,
    Fall,
    AirJump,
    Dash,
    WallGrab,
    WallJump,
}

public class PlayerStateFactory
{
    private PlayerStateMachine _context;
    private Dictionary<PlayerStates, PlayerBaseState> _states = new Dictionary<PlayerStates, PlayerBaseState>();

    public PlayerStateFactory(PlayerStateMachine currentContext)
    {
        _context = currentContext;
        _states[PlayerStates.Grounded] = new PlayerGroundedState(_context, this);
        _states[PlayerStates.Jump] = new PlayerJumpState(_context, this);
        _states[PlayerStates.Fall] = new PlayerFallState(_context, this);
        _states[PlayerStates.Idle] = new PlayerIdleState(_context, this);
        _states[PlayerStates.Run] = new PlayerRunState(_context, this);
        _states[PlayerStates.Crouch] = new PlayerCrouchState(_context, this);
        _states[PlayerStates.Roll] = new PlayerRollState(_context, this);
        _states[PlayerStates.AirJump] = new PlayerAirJumpState(_context, this);
        _states[PlayerStates.Dash] = new PlayerDashState(_context, this);
        _states[PlayerStates.WallGrab] = new PlayerWallGrabState(_context, this);
        _states[PlayerStates.WallJump] = new PlayerWallJumpState(_context, this);
    }

    public PlayerBaseState Grounded()
    {
        return _states[PlayerStates.Grounded];
    }

    public PlayerBaseState Jump()
    {
        return _states[PlayerStates.Jump];
    }

    public PlayerBaseState Idle()
    {
        return _states[PlayerStates.Idle];
    }

    public PlayerBaseState Run()
    {
        return _states[PlayerStates.Run];
    }

    public PlayerBaseState Crouch()
    {
        return _states[PlayerStates.Crouch];
    }

    public PlayerBaseState Roll()
    {
        return _states[PlayerStates.Roll];
    }

    public PlayerBaseState Fall()
    {
        return _states[PlayerStates.Fall];
    }

    public PlayerBaseState AirJump()
    {
        return _states[PlayerStates.AirJump];
    }

    public PlayerBaseState Dash()
    {
        return _states[PlayerStates.Dash];
    }

    public PlayerBaseState WallGrab()
    {
        return _states[PlayerStates.WallGrab];
    }

    public PlayerBaseState WallJump()
    {
        return _states[PlayerStates.WallJump];
    }
}
