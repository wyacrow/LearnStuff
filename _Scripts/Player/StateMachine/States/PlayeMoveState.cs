using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[Serializable]
public class PlayerMoveState : PlayerState
{
    public void Init(Player _player, PlayerMoveStateMachine _stateMachine)
    {
        Init(_player, _stateMachine);
        player = _player;
        stateMachine = _stateMachine; 
    }
}
