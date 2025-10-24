using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PlayerState : ScriptableObject, IState
{
    public string stateName;
    protected Player player;
    protected PlayerStateMachine stateMachine;
    public void Init(Player _player, PlayerStateMachine _stateMachine)
    {
        player = _player;
    }
    public virtual void Enter()
    {

    }
    public virtual void Exit()
    {

    }

    public virtual void FrameUpdate()
    {

    }

    public virtual void LogicUpdate()
    {

    }

    public virtual void OnAnimationExitEvent()
    {

    }
    
    public virtual void OnAnimationTranslateEvent(IState state)
    {

    }

    private void OnValidate()
    {
#if UNITY_EDITOR
        stateName = name;
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }
}
