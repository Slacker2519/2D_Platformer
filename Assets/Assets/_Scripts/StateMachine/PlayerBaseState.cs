using UnityEngine;

public abstract class PlayerBaseState
{
    private bool _isRootState = false;
    private readonly PlayerStateMachine _ctx;
    private readonly PlayerStateFactory _factory;
    private PlayerBaseState _currentSubState;
    private PlayerBaseState _currentSuperState;
    
    protected bool _IsRootState { set { _isRootState = value; } }
    protected PlayerStateMachine _Ctx {get { return _ctx; }}
    protected PlayerStateFactory _Factory  { get { return _factory; } }

    protected PlayerBaseState _CurrentSubState
    {
        get { return _currentSubState; }
        set { _currentSubState = value; }
    }

    public PlayerBaseState(PlayerStateMachine currentContext, PlayerStateFactory playerStateFactory)
    {
        _ctx = currentContext;
        _factory = playerStateFactory;
    }
    
    public abstract void EnterState();
    public abstract void InitializeSubState();
    public abstract void UpdateState();
    public abstract void CheckSwitchStates();
    public abstract void ExitState();

    private void SetSuperState(PlayerBaseState newSuperState)
    {
        if (_isRootState)
        {
            Debug.LogError("root state cant set super state");
            return;
        }
        
        _currentSuperState = newSuperState;
    }

    protected void SetSubState(PlayerBaseState newSubState)
    {
        if (!_isRootState)
        {
            Debug.LogError("sub state cant set sub state");
            return;
        }
        
        _currentSubState = newSubState;
        newSubState.SetSuperState(this);
    }

    public void UpdateStates()
    {
        UpdateState();
        if (_isRootState && _ctx.CurrentState != this) return;
        _currentSubState?.UpdateStates();
    }

    protected void SwitchState(PlayerBaseState newState)
    {
        if (newState == this) return;
        
        ExitState();
        
        if (_isRootState) 
            _Ctx.CurrentState = newState;
        else if (_currentSuperState != null)
            _currentSuperState.SetSubState(newState);
        
        newState.EnterState();
    }

    protected void PlayAnimation(PlayerStates state)
    {
        if (!_isRootState && !(_currentSuperState is PlayerGroundedState)) return;
        _ctx.SetAnimation(state);
    }
}
