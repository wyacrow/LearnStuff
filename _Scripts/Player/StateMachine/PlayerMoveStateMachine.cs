using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[Serializable]
public class PlayerMoveStateMachine : PlayerStateMachine
{
    public enum MovementSet
    {
        UnArmed,
        SwordAndShield,
        Bow,
    }
    public List<AnimationGroup> animationGroups;
    public MovementSet currentSet;
    public override void InitPlayer(Player _player)
    {
        base.InitPlayer(_player);
        InitState(defaultState);
        currentSet = MovementSet.UnArmed;
    }
    public AnimationGroup GetAnimationGroup(MovementSet index)
    {
        return animationGroups[(int)index];
    }

    public void SetMovementAnimGroup(MovementSet index)
    {
        if (currentSet == index)
            return;
        currentSet = index;
        player.animHandler.RebindAnimationSet(GetAnimationGroup(index));
    }
}
