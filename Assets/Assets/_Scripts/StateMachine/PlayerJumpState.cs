using UnityEngine;

public class PlayerJumpState : PlayerBaseState
{
    public PlayerJumpState(PlayerStateMachine currentContext, PlayerStateFactory playerStateFactory)
        : base(currentContext, playerStateFactory)
    {
        _IsRootState = true;
    }
    
    public override void EnterState()
    {
        Debug.Log("Entered PlayerJumpState");
        InitializeSubState();
        _CurrentSubState?.EnterState();
        OnJump();
        PlayAnimation(PlayerStates.Jump);
    }
    
    public override void InitializeSubState()
    {
        if (_Ctx.Controller.MoveInput == 0f) 
            SetSubState(_Factory.Idle());
        else if (Mathf.Abs(_Ctx.Controller.MoveInput) > 0.01f)
            SetSubState(_Factory.Run());
    }
    
    public override void UpdateState()
    {
        CheckSwitchStates();
    }
    
    public override void CheckSwitchStates()
    {
        if (_Ctx.Rigidbody2D.linearVelocity.y <= 0f)
            SwitchState(_Factory.Fall());
        else if (Mathf.Abs(_Ctx.Rigidbody2D.linearVelocity.y) == 0f && _Ctx.IsGrounded)
            SwitchState(_Factory.Grounded());
        else if (_Ctx.CanAirJump)
            SwitchState(_Factory.AirJump());
        else if (_Ctx.CanDash)
            SwitchState(_Factory.Dash());
        else if (_Ctx.IsWallTouched)
            SwitchState(_Factory.WallGrab());
    }
    
    public override void ExitState()
    {
        Debug.Log("Exited PlayerJumpState");
        _CurrentSubState?.ExitState();
        _CurrentSubState = null;
    }

    private void OnJump()
    {
        _Ctx.ConsumeJump();
        Vector2 v = _Ctx.Rigidbody2D.linearVelocity;
        _Ctx.Rigidbody2D.linearVelocity = new Vector2(v.x, _Ctx.JumpForce);
    }
}
