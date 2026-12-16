using UnityEngine;

public class PlayerIdleState : PlayerBaseState
{
    public PlayerIdleState(PlayerStateMachine currentContext, PlayerStateFactory playerStateFactory) 
        : base(currentContext, playerStateFactory){}
    
    public override void EnterState()
    {
        Debug.Log("Entering PlayerIdleState");
    }
    
    public override void InitializeSubState() { }
    
    public override void UpdateState()
    {
        CheckSwitchStates();
    }
    
    public override void CheckSwitchStates()
    {
        if (_Ctx.Controller.MoveInput == 0 && _Ctx.IsCrouching)
            SwitchState(_Factory.Crouch());
        else if (Mathf.Abs(_Ctx.Controller.MoveInput) > 0.01f && !_Ctx.IsCrouching)
            SwitchState(_Factory.Run());
        else if (Mathf.Abs(_Ctx.Controller.MoveInput) > 0.01f && _Ctx.IsCrouching)
            SwitchState(_Factory.Roll());
    }
    
    public override void ExitState()
    {
        Debug.Log("Exited PlayerIdleState");
    }
}
