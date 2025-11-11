using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Utils;
[CreateAssetMenu(fileName = "Run", menuName = "PlayerStates/Move/Run")]
[Serializable]
public class PlayerRunState : PlayerMoveState
{
    public float RunningSpeed = 5f;
    private GameTimer timer;
    public override void Enter()
    {
        base.Enter();
        player.anim.CrossFadeInFixedTime("Run", .2f);
        player.SetVelocityThreshold(RunningSpeed);
    }

    public override void Exit()
    {
        base.Exit();
        TimerManager.Instance.UnregisterTimer(timer);
    }
    public override void FrameUpdate()
    {
        base.FrameUpdate();
        TargetlessMove();
    }
    private void TargetlessMove()
    {
        if (player.isBusy)
        {
            return;
        }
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
        timer = TimerManager.Instance.GetTimer(.2f, CheckDash);
    }
    private void CheckDash()
    {
        if (!InputHandler.Instance.dashFlag)
        {
            stateMachine.ChangeState(stateMachine.GetState("Dash"));
        }
    }
}
