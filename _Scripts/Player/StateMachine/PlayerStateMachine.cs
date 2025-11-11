using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
[Serializable]
public class PlayerStateMachine : StateMachine
{
    public List<PlayerState> playerStates;
    public Dictionary<string, PlayerState> stateDic = new();
    public PlayerState defaultState;
    protected Player player;
    public virtual void InitPlayer(Player _player)
    {
        player = _player;
        foreach (var state in playerStates)
        {
            state.Init(_player, this);
            stateDic.Add(state.stateName, state);
        }
    }

    public PlayerState GetState(string name)
    {
        if (stateDic.ContainsKey(name))
        {
            return stateDic[name];
        }
        else
        {
            Debug.Log("Cannot find state: " + name);
            return null;
        }
    }

    public void SetAnimGroup(AnimationGroup animGroup)
    {
        player.animHandler.RebindAnimationSet(animGroup);
    }
    public override void ChangeState(IState nextState)
    {
        PlayerState nexPlayerState = nextState as PlayerState;
        // 能打断的动画状态不会被触发
        if (player.isBusy && !nexPlayerState.isInterruptable)
            return;
        base.ChangeState(nextState);
    }
}
