using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class PlayerBaseState
{
    protected PlayerStateMachine _context;
    public PlayerBaseState(PlayerStateMachine _currentContext)
    {
        _context =_currentContext;
    }   

    public abstract void EnterState();
    public abstract void UpdateState();
    public abstract void ExitState();
}
