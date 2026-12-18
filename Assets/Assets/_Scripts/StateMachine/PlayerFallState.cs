using UnityEngine;

public class PlayerFallState : PlayerBaseState
{
    public PlayerFallState(PlayerStateMachine currentContext, PlayerStateFactory playerStateFactory)
        : base(currentContext, playerStateFactory)
    {
        _IsRootState = true;
    }
    
    public override void EnterState()
    {
        Debug.Log("Entered PlayerFallState");
        InitializeSubState();
        _CurrentSubState?.EnterState();
        PlayAnimation(PlayerStates.Fall);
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
        if (_Ctx.IsGrounded)
            SwitchState(_Factory.Grounded());
        else if (_Ctx.JumpRequested)
            SwitchState(_Factory.Jump());
    }
    
    public override void ExitState()
    {
        Debug.Log("Exited PlayerFallState");
        _CurrentSubState?.ExitState();
        _CurrentSubState =  null;
    }
}
