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
    public virtual void Init(Player _player, PlayerStateMachine _stateMachine)
    {
        player = _player;
        stateMachine = _stateMachine;
    }
    public virtual void Enter()
    {
        AddCallback();
    }
    public virtual void Exit()
    {
        RemoveCallback();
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
    
    public virtual void AddCallback()
    {

    }
    
    public virtual void RemoveCallback()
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
