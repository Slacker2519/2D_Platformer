using UnityEngine;

public class PlayerWallGrabState : PlayerBaseState
{
    public PlayerWallGrabState(PlayerStateMachine currentContext, PlayerStateFactory playerStateFactory)
        : base(currentContext, playerStateFactory)
    {
        _IsRootState = true;
    }
    
    public override void EnterState()
    {
        Debug.Log("Enter PlayerWallGrabState");
        _Ctx.WallDir = _Ctx.Controller.Facing;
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
        if (_Ctx.Controller.MoveDirection != 0 && _Ctx.Controller.MoveDirection != _Ctx.WallDir)
            SwitchState(_Factory.Fall());
        else if (_Ctx.CanWallJump)
            SwitchState(_Factory.WallJump());
    }

    public override void ExitState()
    {
        Debug.Log("Exit PlayerWallGrabState");
        _Ctx.Rigidbody2D.gravityScale = _Ctx.GravityScale;
    }
}
