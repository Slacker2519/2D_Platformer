using UnityEngine;

public class PlayerGroundedState : PlayerBaseState
{
    public PlayerGroundedState(PlayerStateMachine currentContext, PlayerStateFactory playerStateFactory)
        : base(currentContext, playerStateFactory)
    {
        _IsRootState = true;
    }
    
    public override void EnterState()
    {
        Debug.Log("Entered PlayerGroundedState");
        InitializeSubState();
        _CurrentSubState?.EnterState();
        _Ctx.ResetAirJump();
        _Ctx.ResetDash();
    }
    
    public override void InitializeSubState()
    {
        if (!_Ctx.IsCrouching && Mathf.Abs(_Ctx.Controller.MoveInput) > 0.01f)
            SetSubState(_Factory.Run());
        else if (_Ctx.IsCrouching && Mathf.Abs(_Ctx.Controller.MoveInput) > 0.01f)
            SetSubState(_Factory.Roll());
        else if (_Ctx.IsCrouching && _Ctx.Controller.MoveInput == 0f)
            SetSubState(_Factory.Crouch());
        else if (!_Ctx.IsCrouching && _Ctx.Controller.MoveInput == 0f)
            SetSubState(_Factory.Idle());
    }
    
    public override void UpdateState()
    {
        CheckSwitchStates();
    }
    
    public override void CheckSwitchStates()
    {
        if (_Ctx.CanJump)
            SwitchState(_Factory.Jump());
        else if (!_Ctx.IsGrounded)
            SwitchState(_Factory.Fall());
        else if (_Ctx.CanDash)
            SwitchState(_Factory.Dash());
    }
    
    public override void ExitState()
    {
        Debug.Log("Exited PlayerGroundedState");
        _CurrentSubState?.ExitState();
        _CurrentSubState = null;
    }
}
