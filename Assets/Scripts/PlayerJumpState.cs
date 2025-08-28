using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJumpState : PlayerBaseState
{
    // Start is called before the first frame update
        public PlayerJumpState(PlayerStateMachine context) : base(context) { }
    public override void EnterState()
    {
        if (_context.characterController.isGrounded)
        {
            _context.Velocity.y = _context.InitialVelocity;
            _context.IsJumping = false;
        }
    }
    public override void UpdateState()
    {

        Vector3 MovePlayer = _context.CalculateMovement();
        _context.characterController.Move(MovePlayer * Time.deltaTime);
        if (_context.IsAttacking) {
            _context.SetState(_context.AttackState);
        }
        if (_context.characterController.isGrounded && _context.Velocity.y <= _context.groundedGravity)
        {
            _context.SetState(_context.movementInput.sqrMagnitude > 0.01 ? _context.WalkState : _context.IdleState);

        }
        
        
    }
    public override void ExitState()
    {

    }
}
