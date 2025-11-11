using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[Serializable]
public class PlayerCombatState : PlayerState
{
    public override void Init(Player _player, PlayerStateMachine _stateMachine)
    {
        PlayerCombatStateMachine stateMachine = _stateMachine as PlayerCombatStateMachine;
        if (stateMachine != null)
            base.Init(_player, _stateMachine as PlayerCombatStateMachine);
        else
            Debug.LogError("Wrong StateMachine Type pass in.");
    }
    public override void Enter()
    {
        base.Enter();
        DebuggerUI.Instance.UpdateDebugLine("Combat", "PlayerCombatState : " + GetType());
    }
    public override void AddCallback()
    {
        base.AddCallback();

    }
    public override void RemoveCallback()
    {
        base.RemoveCallback();
    }
    public override void OnAnimationExitEvent()
    {
        base.OnAnimationExitEvent();
    }

}
