using UnityEngine;

public class PlayerCrouchState : PlayerBaseState
{
    public PlayerCrouchState(PlayerStateMachine currentContext, PlayerStateFactory playerStateFactory) 
        : base(currentContext, playerStateFactory){}
    
    public override void EnterState()
    {
        Debug.Log("Entering PlayerCrouchState");
        //play animation
    }
    
    public override void InitializeSubState() { }
    
    public override void UpdateState()
    {
        CheckSwitchStates();
    }
    
    public override void CheckSwitchStates()
    {
        if (!_Ctx.IsCrouching && Mathf.Abs(_Ctx.Controller.MoveInput) > 0.01f)
            SwitchState(_Factory.Run());
        else if (_Ctx.IsCrouching && Mathf.Abs(_Ctx.Controller.MoveInput) > 0.01f)
            SwitchState(_Factory.Roll());
        else if (!_Ctx.IsCrouching && _Ctx.Controller.MoveInput == 0f)
            SwitchState(_Factory.Idle());
    }
    
    public override void ExitState()
    {
        Debug.Log("Exit PlayerCrouchState");
    }
}
