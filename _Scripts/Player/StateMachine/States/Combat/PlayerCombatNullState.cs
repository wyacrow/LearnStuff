using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "Null", menuName = "PlayerStates/Combat/null")]
public class PlayerCombatNullState : PlayerCombatState
{
    public override void Enter()
    {
        base.Enter();
    }
    public override void Exit()
    {
        base.Exit();
    }
    public override void AddCallback()
    {
        base.AddCallback();
        InputHandler.Instance.leftMouseDownCallback += ToAttack;
    }
    public override void RemoveCallback()
    {
        base.RemoveCallback();
        InputHandler.Instance.leftMouseDownCallback -= ToAttack;
    }
    private void ToAttack()
    {
        stateMachine.ChangeState(stateMachine.GetState("Attack"));
    }
}
