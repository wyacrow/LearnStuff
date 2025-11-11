using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Utils;
[CreateAssetMenu(fileName = "PlayerWalkState", menuName = "PlayerStates/Move/Walk")]
[Serializable]
public class PlayerWalkState : PlayerMoveState
{
    // 刚进入走路状态加减速的效果
    public float a = 2f;
    public float walkSpeed = 2f;
    private float currentSpeed = 0;
    private bool hasTarget = false;
    private GameTimer timer;
    public override void Enter()
    {
        base.Enter();
        Reset();
        player.SetVelocityThreshold(walkSpeed);
        SetMovingBool();
        player.anim.CrossFadeInFixedTime("Walk", 0.2f);
    }

    public override void Exit()
    {
        base.Exit();
        TimerManager.Instance.UnregisterTimer(timer);
    }
    public override void FrameUpdate()
    {
        base.FrameUpdate();
        if (!hasTarget)
            TargetlessMove();
        else
            TargetMove();
    }
    private void TargetlessMove()
    {
        if (player.isBusy)
        {
            return;
        }
        SetPlayerMoveDirection();
        DoFreeRotate();
        SpeedUp();
        player.AddTranslation(currentSpeed);
    }
    private void TargetMove()
    {
        player.anim.SetFloat("Horizontal", InputHandler.Instance.move.x, 0.4f, Time.deltaTime);
        player.anim.SetFloat("Vertical", InputHandler.Instance.move.y, 0.4f, Time.deltaTime);
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        ToIdle();
        if (Input.GetKeyDown(KeyCode.Space))
        {
            hasTarget = !hasTarget;
            player.anim.SetBool("hasTarget", hasTarget);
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
    
    #region Move Functions
    // protected float inputAngle;
    // protected float finalAngle;
    // protected float currentVelocity;
    // protected float smoothTime = 0.1f;
    // protected void DoFreeRotate()
    // {
    //     if (InputHandler.Instance.isMoving)
    //     {
    //         inputAngle = Mathf.Atan2(InputHandler.Instance.move.x,InputHandler.Instance.move.y) * Mathf.Rad2Deg + Camera.main.transform.eulerAngles.y;
    //         finalAngle = Mathf.SmoothDampAngle(player.transform.localEulerAngles.y, inputAngle, ref currentVelocity, smoothTime);
    //         player.transform.localEulerAngles = new Vector3(0, finalAngle, 0);
    //     }
    // }

    // protected void SetPlayerMoveDirection()
    // {
    //     Vector3 targetDir = Vector3.zero;
    //     targetDir = InputHandler.Instance.move.y * Camera.main.transform.forward;
    //     targetDir += InputHandler.Instance.move.x * Camera.main.transform.right;
    //     targetDir.y = 0;
    //     targetDir.Normalize();
    //     player.moveDir = targetDir;
    // }

    private void SpeedUp()
    {
        currentSpeed += a * Time.deltaTime;
        if (currentSpeed > walkSpeed)
        {
            currentSpeed = walkSpeed;
        }
    }

    private void Reset()
    {
        currentSpeed = 0;
        hasTarget = false;
        player.anim.SetBool("hasTarget", false);
    }
    #endregion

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
    #region callback
    private void ToIdle()
    {
        if (InputHandler.Instance.isMoving == false)
            stateMachine.ChangeState(stateMachine.GetState("Idle"));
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
    #endregion 
}
