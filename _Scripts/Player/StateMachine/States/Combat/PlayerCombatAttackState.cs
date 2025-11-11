using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "Attack", menuName = "PlayerStates/Combat/Attack")]

public class PlayerCombatAttackState : PlayerCombatState
{
    public string[] animNames;
    public float[] comboWindow;
    private GameTimer comboBreakTimer;
    private int comboCount = 0;
    private bool comboed = false;
    public override void Enter()
    {
        base.Enter();
        comboCount = 0;
        StartCombo();
    }
    public override void Exit()
    {
        base.Exit();
        TimerManager.Instance.UnregisterTimer(comboBreakTimer);
    }
    public override void AddCallback()
    {
        base.AddCallback();
        InputHandler.Instance.leftMouseDownCallback += TakeCombo;
    }
    public override void RemoveCallback()
    {
        base.RemoveCallback();
        InputHandler.Instance.leftMouseDownCallback -= TakeCombo;
    }

    public override void OnAnimationExitEvent()
    {
        // 动画结束的时候重置comboed，使输入窗口等于连招动画窗口
        if (!comboed)
        {
            base.OnAnimationExitEvent();
            ToNull();
        }
        else
        {
            StartCombo();
            comboed = false;
        }
    }
    private void ToNull()
    {
        stateMachine.ChangeState(stateMachine.GetState("Null"));
    }
    private void TakeCombo()
    {
        comboed = true;
    }
    private void StartCombo()
    {
        player.anim.CrossFadeInFixedTime(animNames[comboCount], .2f);
        comboCount = (comboCount + 1) % animNames.Length;
    }
}
