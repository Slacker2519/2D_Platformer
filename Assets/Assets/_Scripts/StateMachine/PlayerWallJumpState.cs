using UnityEngine;

public class PlayerWallJumpState : PlayerBaseState
{
    public PlayerWallJumpState(PlayerStateMachine currentContext, PlayerStateFactory playerStateFactory)
        : base(currentContext, playerStateFactory)
    {
        _IsRootState = true;
    }

    private int _wallDir;
    private float _lockEndTime;

    public override void EnterState()
    {
        Debug.Log("Enter PlayerWallJumpState");
        
        _wallDir = _Ctx.WallDir;
        _Ctx.ConsumeJump();
        _lockEndTime = Time.time + _Ctx.WallJumpLockTime;

        _Ctx.Controller.SetFacing(-_wallDir);
        _Ctx.Rigidbody2D.linearVelocity = WallJumpDirection() * _Ctx.WallJumpSpeed;
        PlayAnimation(PlayerStates.Jump);
    }

    public override void InitializeSubState() { }

    public override void UpdateState()
    {
        if (Time.time >= _lockEndTime)
        {
            float target = _Ctx.Controller.MoveInput * _Ctx.RunSpeed;
            float vx = _Ctx.Rigidbody2D.linearVelocity.x;
            _Ctx.SetVelocityX(Mathf.MoveTowards(vx, target, _Ctx.AirAcceleration * Time.fixedDeltaTime));
        }
        
        CheckSwitchStates();
    }

    public override void CheckSwitchStates()
    {
        bool locked = Time.time < _lockEndTime;

        if (_Ctx.Rigidbody2D.linearVelocity.y <= 0f)
            SwitchState(_Factory.Fall());
        else if (locked)
            return;
        else if (_Ctx.CanAirJump)
            SwitchState(_Factory.AirJump());
        else if (_Ctx.CanDash)
            SwitchState(_Factory.Dash());
        else if (_Ctx.IsWallTouched)
            SwitchState(_Factory.WallGrab());
    }

    public override void ExitState()
    {
        Debug.Log("Exit PlayerWallJumpState");
    }
    
    private Vector2 WallJumpDirection()
    {
        float rad = _Ctx.WallJumpAngle * Mathf.Deg2Rad;
        return new Vector2(-_wallDir * Mathf.Cos(rad), Mathf.Sin(rad));
    }
}
