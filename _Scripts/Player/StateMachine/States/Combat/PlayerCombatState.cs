using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCombatState : PlayerState
{
    public override void Init(Player _player, PlayerStateMachine _stateMachine)
    {
        PlayerMoveStateMachine stateMachine = _stateMachine as PlayerMoveStateMachine;
        if (stateMachine != null)
            base.Init(_player, _stateMachine as PlayerMoveStateMachine);
        else
            Debug.LogError("Wrong StateMachine Type pass in.");
    }
}
