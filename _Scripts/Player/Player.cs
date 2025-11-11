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
    [SerializeField]
    private PlayerCombatStateMachine playerCombatStateMachine;
    [SerializeField]
    private AnimationGroup defaultGroup;
    private PlayerStats playerStats;
    public bool isBusy ;//{get; private set;}
    public AnimationGroup DefaultGroup
    {
        get
        {
            return defaultGroup;
        }
    }
    void Start()
    {
        moveController = GetComponent<PlayerMoveController>();
        animHandler = GetComponentInChildren<AnimationHandler>();
        anim = GetComponentInChildren<Animator>();
        playerStats = GetComponent<PlayerStats>();
        playerMoveStateMachine.InitPlayer(this);
        playerCombatStateMachine.InitPlayer(this);
    }
    void Update()
    {
        moveController.ResetFrameTranslation();
        // 一般在Move状态机中积累帧内移动向量
        playerMoveStateMachine.Update();
        playerCombatStateMachine.Update();
    }

    void LateUpdate()
    {
        moveController.DoTranslation();
    }

    public void OnAnimationExitEvent()
    {
        playerMoveStateMachine.currentState.OnAnimationExitEvent();
        playerCombatStateMachine.currentState.OnAnimationExitEvent();
    }

    public void UpdateAnimationGroup(AnimationGroup group)
    {
        playerMoveStateMachine.SetAnimGroup(group);
        playerCombatStateMachine.SetAnimGroup(group);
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

    #region Test
    private void Test()
    {
        StopTime();
    }
    private void StopTime()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            Time.timeScale = 0;
        }
        else if (Input.GetKeyDown(KeyCode.N))
        {
            Time.timeScale = 1;
        }
    }
    #endregion 
    #region GetterAndSetter
    public void SetDefaultAnimGroup(AnimationGroup animGroup)
    {
        if (animGroup == null)
        {
            // Log
            return;
        }
        defaultGroup = animGroup;
    }

    public void SetBusy(bool busy)
    {
        isBusy = busy;
    }
    #endregion
}
