using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "PlayerWalkState", menuName = "PlayerStates/Walk")]
[Serializable]
public class PlayerWalkState : PlayerMoveState
{
    public override void Enter()
    {
        base.Enter();
        player.anim.Play("Walk");
    }

    public override void Exit()
    {
        base.Exit();
    }
    public override void FrameUpdate()
    {
        base.FrameUpdate();
        SetPlayerMoveDirection();
        DoFreeRotate();
        player.DoMove();
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (!InputHandler.Instance.isMoving)
        {
            stateMachine.ChangeState(stateMachine.GetState("Idle"));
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
    private float inputAngle;
    private float finalAngle;
    private float currentVelocity;
    private float smoothTime = 0.1f;
    public void DoFreeRotate()
    {
        if (InputHandler.Instance.isMoving)
        {
            inputAngle = Mathf.Atan2(InputHandler.Instance.move.x,InputHandler.Instance.move.y) * Mathf.Rad2Deg + Camera.main.transform.eulerAngles.y;
            finalAngle = Mathf.SmoothDampAngle(player.transform.localEulerAngles.y, inputAngle, ref currentVelocity, smoothTime);
            player.transform.localEulerAngles = new Vector3(0, finalAngle, 0);
        }
    }

    private void SetPlayerMoveDirection()
    {
        Vector3 targetDir = Vector3.zero;
        targetDir = InputHandler.Instance.move.y * Camera.main.transform.forward;
        targetDir += InputHandler.Instance.move.x * Camera.main.transform.right;
        targetDir.y = 0;
        targetDir.Normalize();
        player.moveDir = targetDir;
    }
    #endregion
}
