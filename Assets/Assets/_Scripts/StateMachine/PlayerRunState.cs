using UnityEngine;

public class PlayerRunState : PlayerBaseState
{
    public PlayerRunState(PlayerStateMachine currentContext, PlayerStateFactory playerStateFactory)
        : base(currentContext, playerStateFactory){}
    
    public override void EnterState()
    {
        Debug.Log("Entering PlayerRunState");
        PlayAnimation(PlayerStates.Run);
    }
    
    public override void InitializeSubState()
    {
        
    }
    
    public override void UpdateState()
    {
        _Ctx.Rigidbody2D.linearVelocity = new Vector2(
            _Ctx.Controller.MoveInput * _Ctx.RunSpeed, 
            _Ctx.Rigidbody2D.linearVelocity.y
        );
        
        CheckSwitchStates();
    }
    
    public override void CheckSwitchStates()
    {
        if (_Ctx.IsCrouching && Mathf.Abs(_Ctx.Controller.MoveInput) > 0.01f)
            SwitchState(_Factory.Roll());
        else if (_Ctx.IsCrouching && _Ctx.Controller.MoveInput == 0f)
            SwitchState(_Factory.Crouch());
        else if (!_Ctx.IsCrouching && _Ctx.Controller.MoveInput == 0f)
            SwitchState(_Factory.Idle());
    }
    
    public override void ExitState()
    {
        Debug.Log("Exited PlayerRunState");
    }
}
