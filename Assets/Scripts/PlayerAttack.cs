using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerAttack : PlayerBaseState
{
    public PlayerAttack(PlayerStateMachine context) : base(context) { }

    Vector3 attackOrigin;

    public override void EnterState()
    {
        Debug.Log("Attack State Entered");
        attackOrigin = _context.transform.position + _context.transform.up * 0.5f + _context.transform.forward * 2.0f;
        Debug.DrawLine(_context.transform.position + _context.transform.up * 0.5f, attackOrigin, Color.red, 2.0f);

        Collider[] enemies = Physics.OverlapSphere(attackOrigin, _context.AttackRange, _context.Enemy);
        foreach (Collider hit in enemies)
        {
            EnemyDamage dmg = hit.GetComponent<EnemyDamage>();
            if (dmg != null)
            {
                Debug.Log("Enemy hit: " + hit.name + ", Dealing damage: " + _context.AttackDamage);
                dmg.TakeDamage(_context.AttackDamage);
            }
        }

        _context.IsAttacking = false; // Reset after attack
    }

    public override void UpdateState()
    {
        _context.SetState(_context.movementInput.sqrMagnitude > 0.01f ? _context.WalkState : _context.IdleState);
    }

    public override void ExitState()
    {
        Debug.Log("Exiting Attack State");
    }
}