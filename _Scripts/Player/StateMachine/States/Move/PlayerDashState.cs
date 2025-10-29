using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Utils;
[CreateAssetMenu(fileName = "Dash", menuName = "PlayerStates/Dash")]
[Serializable]
public class PlayerDashState : PlayerMoveState
{
    public AnimationCurve curve;
    public float DashSpeed = 5f;  
    public float DashAnimDuration = 1.2f;
    private float dashTimer;
    public override void Enter()
    {
        base.Enter();
        player.anim.CrossFadeInFixedTime("Rolling", .2f);
        player.SetVelocityThreshold(DashSpeed);
        player.moveDir = player.transform.forward;
        Reset();
    }

    public override void Exit()
    {
        base.Exit();
    }
    public override void FrameUpdate()
    {
        base.FrameUpdate();
        float velocity = VelocityControl();
        Debug.Log(velocity);
        player.AddTranslation(velocity);
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();
    }
    public override void OnAnimationExitEvent()
    {
        base.OnAnimationExitEvent();
        ExitState();
    }
    public override void OnAnimationTranslateEvent(IState state)
    {
        base.OnAnimationTranslateEvent(state);
    }
    private void ExitState()
    {
        SetMovingBool();
        if (InputHandler.Instance.isMoving)
        {
            stateMachine.ChangeState(stateMachine.GetState("Run"));
        }
        else
        {
            stateMachine.ChangeState(stateMachine.GetState("Idle"));
        }
    }
    #region Move Functins
    private float VelocityControl()
    {
        dashTimer += Time.deltaTime;
        return curve.Evaluate(dashTimer) * DashSpeed;
    }
    
    private void Reset()
    {
        dashTimer = 0;
    }
    #endregion
}
