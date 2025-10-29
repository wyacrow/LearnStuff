using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public Animator anim;
    public Vector3 moveDir;
    private PlayerMoveController moveController;
    [SerializeField]
    private PlayerMoveStateMachine playerMoveStateMachine;
    void Start()
    {
        moveController = GetComponent<PlayerMoveController>();
        anim = GetComponentInChildren<Animator>();
        playerMoveStateMachine.InitPlayer(this);
    }
    void Update()
    {
        MoveControl();
    }

    public void OnAnimationExitEvent()
    {
        playerMoveStateMachine.currentState.OnAnimationExitEvent();
    }
    #region Frame Movement
    private void MoveControl()
    {
        moveController.DoTranslation();
        moveController.ResetFrameTranslation();
        playerMoveStateMachine.Update();
    }
    public void AddTranslation(float diredAmount)
    {
        AddTranslation(moveDir * Time.deltaTime * diredAmount);
    }
    public void AddTranslation(Vector3 amount)
    {
        moveController.AddTranslation(amount);
    }
    public void SetVelocityThreshold(float speed)
    {
        moveController.SetVelocityThreshold(speed);
    }
    #endregion
}
