using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public Animator anim;
    public Vector3 moveDir;
    public AnimationHandler animHandler;
    private PlayerMoveController moveController;
    [SerializeField]
    private PlayerMoveStateMachine playerMoveStateMachine;
    void Start()
    {
        moveController = GetComponent<PlayerMoveController>();
        animHandler = GetComponentInChildren<AnimationHandler>();
        anim = GetComponentInChildren<Animator>();
        playerMoveStateMachine.InitPlayer(this);
    }
    void Update()
    {
        moveController.ResetFrameTranslation();
        // 一般在Move状态机中积累帧内移动向量
        playerMoveStateMachine.Update();
    }

    void LateUpdate()
    {
        moveController.DoTranslation();
    }

    public void OnAnimationExitEvent()
    {
        playerMoveStateMachine.currentState.OnAnimationExitEvent();
    }
    #region Frame Movement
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
