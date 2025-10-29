using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Utils;
[CreateAssetMenu(fileName = "Run", menuName = "PlayerStates/Run")]
[Serializable]
public class PlayerRunState : PlayerMoveState
{
    public float RunningSpeed = 5f;  
    public override void Enter()
    {
        base.Enter();
        player.anim.CrossFadeInFixedTime("Run", .2f);
        player.SetVelocityThreshold(RunningSpeed);
    }

    public override void Exit()
    {
        base.Exit();
    }
    public override void FrameUpdate()
    {
        base.FrameUpdate();
        TargetlessMove();
    }
    private void TargetlessMove()
    {
        SetPlayerMoveDirection();
        DoFreeRotate();
        player.AddTranslation(RunningSpeed);

    }
    private void ToIdle()
    {
        if (InputHandler.Instance.isMoving == false)
            stateMachine.ChangeState(stateMachine.GetState("Idle"));
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        ToIdle();
    }
    public override void OnAnimationExitEvent()
    {
        base.OnAnimationExitEvent();
        ToIdle();
    }
    public override void OnAnimationTranslateEvent(IState state)
    {
        base.OnAnimationTranslateEvent(state);
    }
    public override void AddCallback()
    {
        base.AddCallback();
        InputHandler.Instance.dashStartCallback += StateCheckDash;
    }
    public override void RemoveCallback()
    {
        base.RemoveCallback();
        InputHandler.Instance.dashStartCallback -= StateCheckDash;
    }
    private void StateCheckDash()
    {
        TimerManager.Instance.StartTimer(.2f, CheckDash, "Dash check");
    }
    private void CheckDash()
    {
        if (InputHandler.Instance.dashFlag)
        {
            stateMachine.ChangeState(stateMachine.GetState("Run"));
        }
        else
        {
            stateMachine.ChangeState(stateMachine.GetState("Dash"));
        }
    }
}
