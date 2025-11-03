using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[Serializable]
public class PlayerMoveState : PlayerState
{
    public override void Init(Player _player, PlayerStateMachine _stateMachine)
    {
        PlayerMoveStateMachine stateMachine = _stateMachine as PlayerMoveStateMachine;
        if (stateMachine != null)
            base.Init(_player, _stateMachine as PlayerMoveStateMachine);
        else
            Debug.LogError("Wrong StateMachine Type pass in.");
    }

    public override void Enter()
    {
        base.Enter();
        DebuggerUI.Instance.UpdateDebugLine("Move", "PlayerState : " + GetType());
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (Input.GetKeyDown(KeyCode.R))
        {
            PlayerMoveStateMachine moveMachine = stateMachine as PlayerMoveStateMachine;
            moveMachine.SetMovementAnimGroup(PlayerMoveStateMachine.MovementSet.SwordAndShield);
        }
    }
    protected float inputAngle;
    protected float finalAngle;
    protected float currentVelocity;
    protected float smoothTime = 0.1f;
    protected void DoFreeRotate()
    {
        if (InputHandler.Instance.isMoving)
        {
            inputAngle = Mathf.Atan2(InputHandler.Instance.move.x,InputHandler.Instance.move.y) * Mathf.Rad2Deg + Camera.main.transform.eulerAngles.y;
            finalAngle = Mathf.SmoothDampAngle(player.transform.localEulerAngles.y, inputAngle, ref currentVelocity, smoothTime);
            player.transform.localEulerAngles = new Vector3(0, finalAngle, 0);
        }
    }

    protected void SetPlayerMoveDirection()
    {
        Vector3 targetDir = Vector3.zero;
        targetDir = InputHandler.Instance.move.y * Camera.main.transform.forward;
        targetDir += InputHandler.Instance.move.x * Camera.main.transform.right;
        targetDir.y = 0;
        targetDir.Normalize();
        player.moveDir = targetDir;
    }

    protected void SetMovingBool()
    {
        player.anim.SetBool("isMoving", InputHandler.Instance.isMoving);
    }

}
