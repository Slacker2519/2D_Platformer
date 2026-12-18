using UnityEngine;

public class PlayerDashState : PlayerBaseState
{
    private float _endTime;
    
    public PlayerDashState(PlayerStateMachine currentContext, PlayerStateFactory playerStateFactory)
        : base(currentContext, playerStateFactory)
    {
        _IsRootState = true;
    }

    public override void EnterState()
    {
        Debug.Log("Entered PlayerDashState");

        SetupDash();
    }

    public override void UpdateState()
    {
        _Ctx.Rigidbody2D.linearVelocity = new Vector2(
             _Ctx.Controller.Facing * _Ctx.DashSpeed, 
            _Ctx.Rigidbody2D.linearVelocity.y
        );
        
        CheckSwitchStates();
    }

    public override void CheckSwitchStates()
    {
        if (Time.time < _endTime) return;
        SwitchState(_Ctx.IsGrounded ? _Factory.Grounded() : _Factory.Fall());
    }

    public override void ExitState()
    {
        Debug.Log("Exited PlayerDashState");
        _Ctx.StartDashCooldown();
        _Ctx.Rigidbody2D.linearVelocityX = 0f;
        _Ctx.Rigidbody2D.gravityScale = _Ctx.GravityScale;
        _CurrentSubState?.ExitState();
        _CurrentSubState = null;
    }
    
    private void SetupDash()
    {
        _Ctx.WhenDashCooldown += 1;
        _endTime = Time.time + _Ctx.DashDuration;
        _Ctx.Rigidbody2D.gravityScale = 0f;
        _Ctx.Rigidbody2D.linearVelocity = Vector2.zero;
        _Ctx.CurrentDashNumber -= 1;
        PlayAnimation(PlayerStates.Dash);
    }
}
