using System;
using UnityEngine;
[Serializable]
public class PlayerCombatStateMachine : PlayerStateMachine
{
    public override void InitPlayer(Player _player)
    {
        base.InitPlayer(_player);
        InitState(defaultState);
    }
}
