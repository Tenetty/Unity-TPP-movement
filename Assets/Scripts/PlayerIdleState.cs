using System.Collections;
using System.Collections.Generic;
using TMPro.EditorUtilities;
using UnityEngine;

public class PlayerIdleState : PlayerBaseState
{
    public PlayerIdleState(PlayerStateMachine context) : base(context) { }
    public override void EnterState()
    {
        Debug.Log("Idle State Entered");
    }
    public override void UpdateState()
    {
        if (_context.IsAttacking)
        {
            _context.SetState(_context.AttackState);
            return;
        }
        if (_context.IsJumping)
        {
            _context.SetState(_context.JumpState);
            return;
        }   
        if (_context.movementInput.sqrMagnitude >= 0.01)
        {
            _context.SetState(_context.WalkState);
        }
        _context.characterController.Move(new Vector3(0f, _context.Velocity.y, 0f) * Time.deltaTime);
        
    }   
    public override void ExitState()
    {
        Debug.Log("Exited Idle State");
    }
    
}
