using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateMachine
{
    public IState currentState;
    public StateMachine()
    {

    }
    public void Update()
    {
        currentState.LogicUpdate();
        currentState.FrameUpdate();
    }
    public virtual void ChangeState(IState nextState)
    {
        currentState.Exit();
        currentState = nextState;
        nextState.Enter();
    }

    protected void InitState(IState startState)
    {
        currentState = startState;
        startState.Enter();
    }
}
