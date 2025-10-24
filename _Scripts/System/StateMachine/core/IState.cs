using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IState
{
    void Enter();
    void Exit();
    /// <summary>
    /// 先执行逻辑判断
    /// </summary>
    void LogicUpdate();
    /// <summary>
    /// 具体状态机行为
    /// </summary>
    void FrameUpdate();

    void OnAnimationTranslateEvent(IState state);

    void OnAnimationExitEvent();
}
