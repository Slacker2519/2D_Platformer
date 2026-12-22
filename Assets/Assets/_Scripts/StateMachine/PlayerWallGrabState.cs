using UnityEngine;

public class PlayerWallGrabState : PlayerBaseState
{
    public PlayerWallGrabState(PlayerStateMachine currentContext, PlayerStateFactory playerStateFactory)
        : base(currentContext, playerStateFactory)
    {
        _IsRootState = true;
    }
    
    private int _facing = 1;

    public override void EnterState()
    {
        _facing = _Ctx.Controller.Facing;
        _Ctx.Rigidbody2D.linearVelocity = Vector2.zero;
        _Ctx.Rigidbody2D.gravityScale = 0;
        PlayAnimation(PlayerStates.WallGrab);
        _Ctx.ResetAirJump();
        _Ctx.ResetDash();
    }

    public override void UpdateState()
    {
        CheckSwitchStates();
    }

    public override void CheckSwitchStates()
    {
        if (_Ctx.Controller.MoveDirection != 0 && _Ctx.Controller.MoveDirection != _facing)
            SwitchState(_Factory.Fall());
    }

    public override void ExitState()
    {
        _Ctx.Rigidbody2D.gravityScale = _Ctx.GravityScale;
    }
}
