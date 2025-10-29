using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "Dash", menuName = "PlayerStates/Dash")]
[Serializable]
public class PlayerDashState : PlayerMoveState
{
    public AnimationCurve curve;
    public float DashSpeed = 5f;  
    public float DashAnimDuration = 0.5f;
    private float dashTimer;
    public override void Enter()
    {
        base.Enter();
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
        player.DoMove(velocity);
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();
    }
    public override void OnAnimationExitEvent()
    {
        base.OnAnimationExitEvent();
    }
    public override void OnAnimationTranslateEvent(IState state)
    {
        base.OnAnimationTranslateEvent(state);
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
