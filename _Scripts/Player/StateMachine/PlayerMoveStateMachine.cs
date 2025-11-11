using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[Serializable]
public class PlayerMoveStateMachine : PlayerStateMachine
{

    public override void InitPlayer(Player _player)
    {
        base.InitPlayer(_player);
        InitState(defaultState);
    }


}
