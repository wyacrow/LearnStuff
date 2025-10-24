using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "PlayerIdleState", menuName = "PlayerStates/Idle")]
[Serializable]
public class PlayerIdleState : PlayerMoveState
{
    public override void Enter()
    {
        base.Enter();
        player.anim.Play("Idle");
    }

    public override void Exit()
    {
        base.Exit();
    }
    public override void FrameUpdate()
    {
        base.FrameUpdate();
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (InputHandler.Instance.isMoving)
        {
            stateMachine.ChangeState(stateMachine.GetState("Walk"));
        }
    }
    public override void OnAnimationExitEvent()
    {
        base.OnAnimationExitEvent();
    }
    public override void OnAnimationTranslateEvent(IState state)
    {
        base.OnAnimationTranslateEvent(state);
    }

}
