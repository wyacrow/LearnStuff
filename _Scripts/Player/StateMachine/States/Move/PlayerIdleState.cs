using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Utils;
[CreateAssetMenu(fileName = "PlayerIdleState", menuName = "PlayerStates/Move/Idle")]
[Serializable]
public class PlayerIdleState : PlayerMoveState
{
    private GameTimer timer;
    public override void Enter()
    {
        base.Enter();
        SetMovingBool();
    }

    public override void AddCallback()
    {
        base.AddCallback();
        InputHandler.Instance.moveStartCallback += ToWalkState;
        InputHandler.Instance.dashStartCallback += StateCheckDash;
    }
    public override void RemoveCallback()
    {
        base.RemoveCallback();
        InputHandler.Instance.dashStartCallback -= StateCheckDash;
        InputHandler.Instance.moveStartCallback -= ToWalkState;
    }
    public override void Exit()
    {
        base.Exit();
        TimerManager.Instance.UnregisterTimer(timer);
    }
    public override void FrameUpdate()
    {
        base.FrameUpdate();
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();
    }

    private void StateCheckDash()
    {
        timer = TimerManager.Instance.GetTimer(.2f, CheckDash);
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

    #region inputCallbacks
    private void ToWalkState()
    {
        stateMachine.ChangeState(stateMachine.GetState("Walk"));
    }

        
    #endregion 
}
