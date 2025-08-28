using System.Collections;
using System.Collections.Generic;
using TMPro.EditorUtilities;
using UnityEngine;

public class PlayerWalkState : PlayerBaseState
{
    // Start is called before the first frame update
    public PlayerWalkState(PlayerStateMachine context) : base(context) { }
    public override void EnterState()
    {

    }
    public override void UpdateState()
    {
        if (_context.movementInput.sqrMagnitude < 0.01)
        {
            _context.SetState(_context.IdleState);
        }
        if (_context.IsJumping ) {
            _context.SetState(_context.JumpState);
        }
        if (_context.IsAttacking) {
            _context.SetState(_context.AttackState);
        }
        Vector3 MovePlayer = _context.CalculateMovement();
        _context.characterController.Move(MovePlayer * Time.deltaTime);
    }
    public override void ExitState()
    {
    }
}
