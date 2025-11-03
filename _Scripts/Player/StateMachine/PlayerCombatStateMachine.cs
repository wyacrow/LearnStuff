using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCombatStateMachine : PlayerStateMachine
{
    public override void InitPlayer(Player _player)
    {
        base.InitPlayer(_player);
        InitState(defaultState);
    }
}
